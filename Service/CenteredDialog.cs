using System.Media;

namespace Device_Config_Tool.Service
{
    /// <summary>
    /// The tool's message dialog.
    ///
    /// A Win32 message box is positioned by the shell, and on this platform it lands in a corner of
    /// the screen rather than over the application — passing an owner window does not change that.
    /// This form is laid out and positioned here instead, so a dialog always appears in the middle
    /// of the window that raised it. It also picks up <see cref="UiScaler.Factor"/>, so it matches
    /// the rest of the interface on a large display.
    /// </summary>
    internal sealed class CenteredDialog : Form
    {
        private CenteredDialog(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            float scale = UiScaler.Factor;
            Font source = SystemFonts.MessageBoxFont ?? DefaultFont;

            Text = caption;
            Font = new Font(source.FontFamily, source.Size * scale, source.Style);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.Manual;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.Window;

            int pad = Px(14, scale);

            // Docking is applied in reverse child order, so the strip added last claims the bottom
            // and the content pane fills what is left.
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(pad, pad, pad, Px(10, scale)),
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            Icon? glyph = GlyphFor(icon);
            if (glyph != null)
            {
                content.Controls.Add(new PictureBox
                {
                    Image = glyph.ToBitmap(),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(Px(32, scale), Px(32, scale)),
                    Margin = new Padding(0, 0, Px(14, scale), 0),
                }, 0, 0);
            }

            content.Controls.Add(new Label
            {
                Text = message,
                AutoSize = true,
                MaximumSize = new Size(Px(430, scale), 0),
                Margin = new Padding(0, Px(4, scale), 0, 0),
            }, 1, 0);

            var strip = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(pad, Px(8, scale), pad, pad),
                BackColor = SystemColors.Control,
            };

            foreach ((string label, DialogResult result, bool accept, bool cancel) in LayoutFor(buttons))
            {
                var button = new Button
                {
                    Text = label,
                    DialogResult = result,
                    Size = new Size(Px(90, scale), Px(28, scale)),
                    Margin = new Padding(Px(8, scale), 0, 0, 0),
                };

                strip.Controls.Add(button);
                if (accept) AcceptButton = button;
                if (cancel) CancelButton = button;
            }

            Controls.Add(content);
            Controls.Add(strip);
        }

        /// <summary>Shows the dialog centred on <paramref name="owner"/>, or on the screen.</summary>
        internal static DialogResult Show(IWin32Window? owner, string message, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            Play(icon);

            using var dialog = new CenteredDialog(message, caption, buttons, icon);
            Form? parent = owner as Form;

            if (parent is { Visible: true, IsDisposed: false })
            {
                dialog.CenterOn(parent.Bounds);
                return dialog.ShowDialog(parent);
            }

            dialog.CenterOn(Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 800, 600));
            return dialog.ShowDialog();
        }

        /// <summary>
        /// Places the dialog in the middle of <paramref name="area"/> without letting it hang off
        /// the edge of the display it lands on.
        /// </summary>
        private void CenterOn(Rectangle area)
        {
            Size size = PreferredSize;
            Rectangle work = Screen.FromRectangle(area).WorkingArea;

            int x = area.Left + (area.Width - size.Width) / 2;
            int y = area.Top + (area.Height - size.Height) / 2;

            Location = new Point(
                Math.Max(work.Left, Math.Min(x, work.Right - size.Width)),
                Math.Max(work.Top, Math.Min(y, work.Bottom - size.Height)));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // AutoSize settles only once the form is laid out, so re-centre against the real size.
            if (Owner != null)
            {
                CenterOn(Owner.Bounds);
            }

            // Focus follows the Controls collection otherwise, which lands on whichever button was
            // added first. A focused Button swallows Enter, so the default would never be pressed.
            if (AcceptButton is Button accept)
            {
                accept.Select();
            }
        }

        private static IEnumerable<(string Label, DialogResult Result, bool Accept, bool Cancel)> LayoutFor(
            MessageBoxButtons buttons)
        {
            // Reversed: the strip flows right to left, so the first entry sits furthest right.
            switch (buttons)
            {
                case MessageBoxButtons.OKCancel:
                    yield return ("Cancel", DialogResult.Cancel, false, true);
                    yield return ("OK", DialogResult.OK, true, false);
                    break;

                case MessageBoxButtons.YesNo:
                    yield return ("No", DialogResult.No, false, false);
                    yield return ("Yes", DialogResult.Yes, true, false);
                    break;

                case MessageBoxButtons.YesNoCancel:
                    yield return ("Cancel", DialogResult.Cancel, false, true);
                    yield return ("No", DialogResult.No, false, false);
                    yield return ("Yes", DialogResult.Yes, true, false);
                    break;

                case MessageBoxButtons.RetryCancel:
                    yield return ("Cancel", DialogResult.Cancel, false, true);
                    yield return ("Retry", DialogResult.Retry, true, false);
                    break;

                default:
                    yield return ("OK", DialogResult.OK, true, true);
                    break;
            }
        }

        private static Icon? GlyphFor(MessageBoxIcon icon) => icon switch
        {
            MessageBoxIcon.Error => SystemIcons.Error,             // also Hand and Stop
            MessageBoxIcon.Question => SystemIcons.Question,
            MessageBoxIcon.Warning => SystemIcons.Warning,         // also Exclamation
            MessageBoxIcon.Information => SystemIcons.Information,  // also Asterisk
            _ => null,
        };

        private static void Play(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Error: SystemSounds.Hand.Play(); break;
                case MessageBoxIcon.Question: SystemSounds.Question.Play(); break;
                case MessageBoxIcon.Warning: SystemSounds.Exclamation.Play(); break;
                case MessageBoxIcon.Information: SystemSounds.Asterisk.Play(); break;
            }
        }

        private static int Px(int value, float scale) => (int)MathF.Round(value * scale);
    }
}
