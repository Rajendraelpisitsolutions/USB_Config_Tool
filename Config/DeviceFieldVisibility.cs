using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    /// <summary>
    /// Hides individual parameters for a device, the way Tabs_&lt;DevID&gt; hides whole tabs:
    ///
    ///     &lt;add key="HideFields_ET3100_2418_003" value="PPR,SATCOM_PostTime,BuzzTime" /&gt;
    ///
    /// A name is matched against the control's own Name, so no per-tab table has to be written and
    /// a new field is covered the moment it exists. The label beside a hidden box goes with it, and
    /// a row left with nothing visible is collapsed, so the fields below move up instead of leaving
    /// a hole - the same treatment the PLC rows already get when the PLC count drops.
    ///
    /// Only what this class hid is ever shown again. Tabs hide their own fields for other reasons -
    /// MQTT against TCP, RTU against TCP - and forcing everything visible would undo that.
    /// </summary>
    internal static class DeviceFieldVisibility
    {
        private static readonly List<Control> Hidden = new();
        private static readonly Dictionary<(TableLayoutPanel Panel, int Row), float> Collapsed = new();

        /// <summary>Applies one device's hide list across the pages given.</summary>
        public static void Apply(string? list, params Control?[] pages)
        {
            Restore();

            var names = (list ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(name => name.Trim())
                .Where(name => name.Length > 0)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (names.Count == 0)
            {
                return;
            }

            foreach (Control? page in pages)
            {
                if (page != null && !page.IsDisposed)
                {
                    HideIn(page, names);
                }
            }

            CollapseEmptyRows();
        }

        /// <summary>Puts back everything a previous call hid, and nothing else.</summary>
        private static void Restore()
        {
            foreach (Control control in Hidden)
            {
                if (!control.IsDisposed)
                {
                    control.Visible = true;
                }
            }

            Hidden.Clear();

            foreach (var ((panel, row), height) in Collapsed)
            {
                if (!panel.IsDisposed && row < panel.RowStyles.Count)
                {
                    panel.RowStyles[row].Height = height;
                }
            }

            Collapsed.Clear();
        }

        private static void HideIn(Control parent, HashSet<string> names)
        {
            foreach (Control control in parent.Controls)
            {
                if (names.Contains(control.Name))
                {
                    Hide(control);
                    HideLabelBeside(control);
                }
                else if (control.HasChildren)
                {
                    HideIn(control, names);
                }
            }
        }

        private static void Hide(Control control)
        {
            if (control.Visible)
            {
                control.Visible = false;
                Hidden.Add(control);
            }
        }

        /// <summary>
        /// The caption for a field is the control to its left in the same table row, which is how
        /// every page here is laid out. Hiding the box on its own would leave the label stranded.
        /// </summary>
        private static void HideLabelBeside(Control control)
        {
            if (control.Parent is not TableLayoutPanel table)
            {
                return;
            }

            TableLayoutPanelCellPosition cell = table.GetPositionFromControl(control);

            for (int column = cell.Column - 1; column >= 0; column--)
            {
                Control? neighbour = table.GetControlFromPosition(column, cell.Row);
                if (neighbour == null)
                {
                    continue;
                }

                if (neighbour is Label)
                {
                    Hide(neighbour);
                }

                return;
            }
        }

        /// <summary>A row whose every control is hidden gives its height back.</summary>
        private static void CollapseEmptyRows()
        {
            foreach (var group in Hidden
                         .Where(control => control.Parent is TableLayoutPanel)
                         .GroupBy(control => (TableLayoutPanel)control.Parent!))
            {
                TableLayoutPanel table = group.Key;

                foreach (int row in group
                             .Select(control => table.GetPositionFromControl(control).Row)
                             .Distinct())
                {
                    if (row < 0 || row >= table.RowStyles.Count)
                    {
                        continue;
                    }

                    bool anythingLeft = false;
                    for (int column = 0; column < table.ColumnCount; column++)
                    {
                        Control? cell = table.GetControlFromPosition(column, row);
                        if (cell != null && cell.Visible)
                        {
                            anythingLeft = true;
                            break;
                        }
                    }

                    if (!anythingLeft && !Collapsed.ContainsKey((table, row)))
                    {
                        Collapsed[(table, row)] = table.RowStyles[row].Height;
                        table.RowStyles[row].Height = 0F;
                    }
                }
            }
        }
    }
}
