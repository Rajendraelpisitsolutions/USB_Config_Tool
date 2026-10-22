using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Device_Config_Tool.Service
{
    /// <summary>
    /// Resizes a whole control tree to match the resolution of the screen the tool is running on.
    ///
    /// The designers in this project were authored against one fixed layout: fonts in absolute
    /// points, absolute <see cref="TableLayoutPanel"/> row heights and hard coded control sizes.
    /// That layout keeps the same pixel size on every display, so the UI is cramped on 1366x768
    /// and lost in empty space on 2560x1440 or 4K. <see cref="Apply(Control[])"/> multiplies every
    /// size, font, margin and padding by <see cref="Factor"/>, the ratio between the screen the
    /// application is on and the baseline resolution the layout was drawn for.
    ///
    /// The factor is derived from physical screen pixels, so it already accounts for the Windows
    /// display scaling setting. WinForms' own automatic scaling is therefore switched off on the
    /// containers we touch, otherwise the two mechanisms would multiply and the UI would be scaled
    /// twice.
    ///
    /// Every input is overridable from App.config: UiScaling, UiBaselineWidth, UiBaselineHeight,
    /// UiMinScale and UiMaxScale.
    /// </summary>
    public static class UiScaler
    {
        /// <summary>
        /// Resolution the designers were laid out against: the main window is 1305px wide and the
        /// login window 1146px, which is a layout drawn to fill a 1366x768 display. Keeping the
        /// baseline at the design resolution means the tool looks exactly as it always has on that
        /// screen, and only grows or shrinks relative to it elsewhere.
        /// </summary>
        private const float DefaultBaselineWidth = 1366f;
        private const float DefaultBaselineHeight = 768f;

        /// <summary>Bounds for the factor, so an unusual display cannot make the UI unusable.</summary>
        private const float DefaultMinScale = 0.60f;
        private const float DefaultMaxScale = 2.50f;

        /// <summary>Below this difference scaling would only cost rounding accuracy.</summary>
        private const float NoOpTolerance = 0.005f;

        private static readonly bool ScalingEnabled = ReadBool("UiScaling", true);
        private static readonly float BaselineWidth = ReadFloat("UiBaselineWidth", DefaultBaselineWidth);
        private static readonly float BaselineHeight = ReadFloat("UiBaselineHeight", DefaultBaselineHeight);
        private static readonly float MinScale = ReadFloat("UiMinScale", DefaultMinScale);
        private static readonly float MaxScale = ReadFloat("UiMaxScale", DefaultMaxScale);

        /// <summary>
        /// Guards against scaling the same control twice, which would square the factor. A weak
        /// table is used so remembering a control never keeps it alive.
        /// </summary>
        private static readonly ConditionalWeakTable<Control, object> AlreadyScaled = new();

        private static float? cachedFactor;

        /// <summary>
        /// Scale factor for the primary screen. Computed once: the forms are opened maximised on
        /// the primary display, and re-scaling a live control tree would accumulate rounding error.
        /// </summary>
        public static float Factor => cachedFactor ??= GetFactor(Screen.PrimaryScreen);

        /// <summary>
        /// Ratio between <paramref name="screen"/> and the baseline resolution. The smaller of the
        /// width and height ratios wins so a wide-but-short display (an ultrawide, or a laptop with
        /// a large taskbar) never grows the UI past the bottom of the screen.
        /// </summary>
        public static float GetFactor(Screen? screen)
        {
            if (!ScalingEnabled || screen == null)
            {
                return 1f;
            }

            Rectangle bounds = screen.Bounds;
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return 1f;
            }

            float factor = Math.Min(bounds.Width / BaselineWidth, bounds.Height / BaselineHeight);
            return Math.Clamp(factor, MinScale, MaxScale);
        }

        /// <summary>
        /// Scales the given forms / user controls, and everything inside them, for the current
        /// screen. Call it straight after InitializeComponent, before the control is shown, and
        /// pass every user control that is created up front but added to the form later.
        /// </summary>
        public static void Apply(params Control[] roots)
        {
            foreach (Control root in roots)
            {
                Apply(root, Factor);
            }
        }

        /// <summary>Scales <paramref name="root"/> and its children by an explicit factor.</summary>
        public static void Apply(Control? root, float factor)
        {
            if (root == null || !ScalingEnabled || Math.Abs(factor - 1f) < NoOpTolerance)
            {
                return;
            }

            // AlreadyScaled.TryAdd would need .NET 8; Add throws on a duplicate key instead.
            if (AlreadyScaled.TryGetValue(root, out _))
            {
                return;
            }
            AlreadyScaled.Add(root, root);

            // Record the design geometry of the whole tree up front. An anchored control keeps a
            // fixed gap to the edges it is attached to, and that gap only means anything measured
            // against the parent size the layout was drawn at. Scaling a parent before its children
            // would corrupt every gap below it, so nothing is written until everything is read.
            root.PerformLayout();
            Dictionary<Control, Geometry> design = new();
            Capture(root, design);

            root.SuspendLayout();
            try
            {
                Scale(root, factor, design, isRoot: true);
            }
            finally
            {
                root.ResumeLayout(performLayout: true);
            }
        }

        /// <summary>Design bounds of a control, plus the parent it was positioned against.</summary>
        private readonly record struct Geometry(Rectangle Bounds, Size ParentClient);

        private static void Capture(Control control, Dictionary<Control, Geometry> into)
        {
            into[control] = new Geometry(control.Bounds, control.Parent?.ClientSize ?? control.Size);

            foreach (Control child in control.Controls)
            {
                Capture(child, into);
            }
        }

        private static void Scale(Control control, float factor, Dictionary<Control, Geometry> design, bool isRoot)
        {
            // WinForms rescales a container by itself whenever its font changes and AutoScaleMode
            // is Font. We are about to change fonts, so turn that off and own the scaling here.
            if (control is ContainerControl container)
            {
                container.AutoScaleMode = AutoScaleMode.None;
            }

            ScaleFont(control, factor, isRoot);
            ScaleBounds(control, factor, design, isRoot);

            switch (control)
            {
                case TableLayoutPanel table:
                    ScaleAbsoluteStyles(table, factor);
                    break;

                case SplitContainer split:
                    ScaleSplitContainer(split, factor);
                    break;
            }

            foreach (Control child in control.Controls)
            {
                Scale(child, factor, design, isRoot: false);
            }
        }

        /// <summary>
        /// Scales the font of controls that carry their own. Controls that inherit theirs are left
        /// alone: they pick up the scaled font of their parent, and scaling them too would apply
        /// the factor a second time. The root always gets an explicit font so that inheritance
        /// starts from a scaled value.
        /// </summary>
        private static void ScaleFont(Control control, float factor, bool isRoot)
        {
            if (!isRoot && !HasOwnFont(control))
            {
                return;
            }

            Font current = control.Font;

            // The previous font is not disposed: an inherited font is shared with other controls,
            // and the ambient default font belongs to WinForms.
            control.Font = new Font(
                current.FontFamily,
                current.Size * factor,
                current.Style,
                current.Unit,
                current.GdiCharSet,
                current.GdiVerticalFont);
        }

        private static bool HasOwnFont(Control control)
        {
            PropertyDescriptor? font = TypeDescriptor.GetProperties(control)["Font"];
            return font != null && font.ShouldSerializeValue(control);
        }

        private static void ScaleBounds(Control control, float factor, Dictionary<Control, Geometry> design, bool isRoot)
        {
            control.Margin = Scale(control.Margin, factor);
            control.Padding = Scale(control.Padding, factor);

            if (!control.MinimumSize.IsEmpty)
            {
                control.MinimumSize = Scale(control.MinimumSize, factor);
            }

            if (!control.MaximumSize.IsEmpty)
            {
                control.MaximumSize = Scale(control.MaximumSize, factor);
            }

            // A SplitContainer owns the bounds of its two panels.
            if (control is SplitterPanel || !design.TryGetValue(control, out Geometry geometry))
            {
                return;
            }

            if (isRoot)
            {
                // A maximised or docked root is sized by Windows / its parent. Anything else (the
                // wait dialog, the user-log flyout) still needs its design size scaled.
                if (control is Form { WindowState: FormWindowState.Normal } form)
                {
                    form.ClientSize = Scale(form.ClientSize, factor);
                }

                return;
            }

            Size size = Scale(geometry.Bounds.Size, factor);
            Size parent = geometry.ParentClient;

            // Docked controls and the children of a layout panel are positioned by their container.
            // Only the size matters, and the container overrides the dimension it owns anyway.
            if (control.Dock != DockStyle.None
                || control.Parent is TableLayoutPanel or FlowLayoutPanel
                || parent.Width <= 0 || parent.Height <= 0)
            {
                control.Size = size;
                return;
            }

            AnchorStyles anchor = control.Anchor;
            bool pinnedRight = anchor.HasFlag(AnchorStyles.Right) && !anchor.HasFlag(AnchorStyles.Left);
            bool pinnedBottom = anchor.HasFlag(AnchorStyles.Bottom) && !anchor.HasFlag(AnchorStyles.Top);

            // A control held to the right or bottom edge cannot be repositioned by rewriting its
            // bounds: WinForms caches the gap from the values we overwrite, and an AutoSize control
            // recalculates it again afterwards, so the control drifts off the pane as the window
            // grows. Those get pinned to a fraction of their parent instead, which is what keeping
            // the same layout at any resolution actually asks for.
            if (pinnedRight || pinnedBottom)
            {
                PinToFarEdge(control, geometry, size, factor, pinnedRight, pinnedBottom);
                return;
            }

            (int x, int width) = ScaleAxis(
                geometry.Bounds.Left, geometry.Bounds.Right, parent.Width, size.Width, factor,
                anchor.HasFlag(AnchorStyles.Left), anchor.HasFlag(AnchorStyles.Right));

            (int y, int height) = ScaleAxis(
                geometry.Bounds.Top, geometry.Bounds.Bottom, parent.Height, size.Height, factor,
                anchor.HasFlag(AnchorStyles.Top), anchor.HasFlag(AnchorStyles.Bottom));

            control.Bounds = new Rectangle(x, y, width, height);
        }

        /// <summary>
        /// Does by hand what the Right / Bottom anchor was meant to do: keep the control the same
        /// distance from that edge, with the distance scaled like everything else. Re-applied on
        /// every parent resize, so it holds however large the window ends up.
        /// </summary>
        private static void PinToFarEdge(
            Control control, Geometry design, Size size, float factor, bool fromRight, bool fromBottom)
        {
            Control parent = control.Parent!;

            int rightGap = Round((design.ParentClient.Width - design.Bounds.Right) * factor);
            int bottomGap = Round((design.ParentClient.Height - design.Bounds.Bottom) * factor);
            int left = Round(design.Bounds.Left * factor);
            int top = Round(design.Bounds.Top * factor);

            control.Size = size;
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            void Place(object? sender, EventArgs e)
            {
                Size now = parent.ClientSize;
                if (now.Width <= 0 || now.Height <= 0)
                {
                    return;
                }

                // Read the live size: an AutoSize control resizes itself once the font is applied.
                control.Location = new Point(
                    fromRight ? now.Width - rightGap - control.Width : left,
                    fromBottom ? now.Height - bottomGap - control.Height : top);
            }

            parent.SizeChanged += Place;
            Place(parent, EventArgs.Empty);
        }

        /// <summary>
        /// Places one axis of an anchored control. What has to scale is the gap to each edge the
        /// control is anchored to, not its raw position: WinForms measures those gaps against the
        /// parent and then holds them as the window grows, so scaling the position alone would
        /// walk a Bottom or Right anchored control straight off the edge.
        /// </summary>
        private static (int Start, int Length) ScaleAxis(
            int nearEdge, int farEdge, int parent, int length, float factor, bool anchorNear, bool anchorFar)
        {
            int nearGap = Round(nearEdge * factor);
            int farGap = Round((parent - farEdge) * factor);

            if (anchorNear && anchorFar)
            {
                // Stretched: both gaps are held, so the control takes whatever is left over.
                return (nearGap, Math.Max(0, parent - nearGap - farGap));
            }

            if (anchorFar)
            {
                return (parent - farGap - length, length);
            }

            return (nearGap, length);
        }

        /// <summary>
        /// Percentage rows and columns already follow the window. Absolute ones are the reason the
        /// forms keep a fixed height on every display, so those are the ones to scale.
        /// </summary>
        private static void ScaleAbsoluteStyles(TableLayoutPanel table, float factor)
        {
            foreach (ColumnStyle column in table.ColumnStyles)
            {
                if (column.SizeType == SizeType.Absolute)
                {
                    column.Width = MathF.Round(column.Width * factor);
                }
            }

            foreach (RowStyle row in table.RowStyles)
            {
                if (row.SizeType == SizeType.Absolute)
                {
                    row.Height = MathF.Round(row.Height * factor);
                }
            }
        }

        /// <summary>
        /// SplitterDistance is deliberately left alone: with FixedPanel.None WinForms keeps the
        /// split as a ratio of the control, so it already follows the window. Only the fixed pixel
        /// metrics around it need scaling.
        /// </summary>
        private static void ScaleSplitContainer(SplitContainer split, float factor)
        {
            split.SplitterWidth = Math.Max(1, Round(split.SplitterWidth * factor));

            int extent = split.Orientation == Orientation.Vertical ? split.Width : split.Height;
            int headroom = Math.Max(0, extent - split.SplitterWidth);

            // Minimums are applied together and must still leave room for the splitter itself,
            // otherwise SplitContainer throws while the panels are being resized.
            int panel1 = Round(split.Panel1MinSize * factor);
            int panel2 = Round(split.Panel2MinSize * factor);

            if (panel1 + panel2 <= headroom)
            {
                split.Panel1MinSize = panel1;
                split.Panel2MinSize = panel2;
            }
        }

        private static Size Scale(Size size, float factor) =>
            new(Round(size.Width * factor), Round(size.Height * factor));

        private static Point Scale(Point point, float factor) =>
            new(Round(point.X * factor), Round(point.Y * factor));

        private static Padding Scale(Padding padding, float factor) =>
            new(Round(padding.Left * factor),
                Round(padding.Top * factor),
                Round(padding.Right * factor),
                Round(padding.Bottom * factor));

        private static int Round(float value) => (int)MathF.Round(value);

        private static bool ReadBool(string key, bool fallback) =>
            bool.TryParse(ConfigurationManager.AppSettings[key], out bool value) ? value : fallback;

        private static float ReadFloat(string key, float fallback)
        {
            string? raw = ConfigurationManager.AppSettings[key];

            return float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) && value > 0f
                ? value
                : fallback;
        }
    }
}
