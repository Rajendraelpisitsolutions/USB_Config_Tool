using Device_Config_Tool.Models;
using Device_Config_Tool.Service;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    public partial class ModbusConfig : UserControl
    {
        private enum ModbusProtocolType
        {
            RTU,
            TCP,
            RTU_TCP
        }

        private Control[] _rtuFields;
        private Control[] _tcpFields;
        private Control[] _clientServerFields;
        private Control[] _allFields;

        public ModbusConfig()
        {
            InitializeComponent();
            InitializeControlGroups();
            InitializeProtocolSelection();
            InitializePlcControls();
        }

        private void ModbusConfigControl_Load(object sender, EventArgs e)
        {
            ModbusInfo();
        }

        #region Initialization

        private void InitializeProtocolSelection()
        {
            cmb_Protocol.DataSource = Enum.GetValues(typeof(ModbusProtocolType));
            cmb_Protocol.SelectedIndexChanged += cmb_Protocol_SelectedIndexChanged;
        }

        [MemberNotNull(nameof(_rtuFields), nameof(_tcpFields), nameof(_clientServerFields), nameof(_allFields))]
        private void InitializeControlGroups()
        {
            _rtuFields = new Control[]
            {
                Lbl_RTUHeader,
                Lbl_SlaveID, txt_SlaveID,
                Lbl_Parity, txt_Parity,
                Lbl_BaudRate, txt_BaudRate,
                Lbl_DataBit, txt_DataBit,
                Lbl_StopBit, txt_StopBit
            };

            _tcpFields = new Control[]
            {
                Lbl_TCPHeader,
                Lbl_ServerIP, txt_ServerIP,
                Lbl_PortNo, txt_PortNo
            };

            _clientServerFields = new Control[]
            {
                Lbl_ClientServerHeader,
                Lbl_ClientServer,
                panel_ClientServer,
                chk_Client,
                chk_Server
            };

            _allFields = new Control[]
            {
                Lbl_RTUHeader,
                Lbl_SlaveID, txt_SlaveID,
                Lbl_Parity, txt_Parity,
                Lbl_BaudRate, txt_BaudRate,
                Lbl_DataBit, txt_DataBit,
                Lbl_StopBit, txt_StopBit,

                Lbl_TCPHeader,
                Lbl_ServerIP, txt_ServerIP,
                Lbl_PortNo, txt_PortNo,

                Lbl_ClientServerHeader,
                Lbl_ClientServer,
                panel_ClientServer,
                chk_Client,
                chk_Server
            };
        }

        #endregion

        #region Load Data

        public void ModbusInfo()
        {
            // Reached from the device thread via condition(); a page disposed on sign-out
            // must not be written to.
            if (IsDisposed || Disposing)
            {
                return;
            }

            ShowAllRows();

            var config = USB_communication.signalConfiguration;

            if (config == null)
            {
                ClearAllFields();
                SetControlsEnabled(false, _allFields);
                return;
            }

            cmb_Protocol.SelectedIndexChanged -= cmb_Protocol_SelectedIndexChanged;

            if (TryParseProtocol(config.ModbusProtocol, out ModbusProtocolType protocol))
            {
                cmb_Protocol.SelectedItem = protocol;
            }
            else
            {
                cmb_Protocol.SelectedIndex = -1;
            }

            cmb_Protocol.SelectedIndexChanged += cmb_Protocol_SelectedIndexChanged;

            // Load values
            txt_SlaveID.Text = config.SlaveID ?? "";
            txt_Parity.Text = config.Parity ?? "";
            txt_BaudRate.Text = config.BaudRate ?? "";
            txt_DataBit.Text = config.DataBit ?? "";
            txt_StopBit.Text = config.StopBit ?? "";
            txt_ServerIP.Text = config.ModbusServerIP ?? "";
            txt_PortNo.Text = config.ModbusPortNo ?? "";

            if (config.ChkMode == 1)
            {
                chk_Client.Checked = true;
                chk_Server.Checked = false;
            }
            else if (config.ChkMode == 2)
            {
                chk_Client.Checked = false;
                chk_Server.Checked = true;
            }
            else if (config.ChkMode == 3)
            {
                chk_Client.Checked = true;
                chk_Server.Checked = true;
            }
            else
            {
                chk_Client.Checked = false;
                chk_Server.Checked = false;
            }



            LoadPlcConfiguration(config);

            ApplyDevicePermissions();
        }

        /// <summary>
        /// Maps the protocol string the device reports onto <see cref="ModbusProtocolType"/>.
        ///
        /// The device writes the combined mode as "TCP/RTU", which Enum.TryParse cannot read - the
        /// enum member is spelt RTU_TCP. The parse failed, the combo was left with nothing selected,
        /// and ApplyProtocolBasedPermissions then returned on its first line before it could enable
        /// anything. That is why Client and Server stayed greyed out on a connected device even
        /// though the device was reporting a mode that allows both.
        ///
        /// Matching on the parts rather than the whole string means the order and the separator stop
        /// mattering: "TCP/RTU", "RTU-TCP", "rtu tcp" and "RTU_TCP" all resolve to the same mode.
        /// </summary>
        private static bool TryParseProtocol(string? value, out ModbusProtocolType protocol)
        {
            protocol = default;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string[] parts = value.ToUpperInvariant()
                                  .Split(new[] { '/', '-', '_', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            bool rtu = parts.Contains("RTU");
            bool tcp = parts.Contains("TCP");

            if (rtu && tcp)
            {
                protocol = ModbusProtocolType.RTU_TCP;
                return true;
            }

            if (rtu)
            {
                protocol = ModbusProtocolType.RTU;
                return true;
            }

            if (tcp)
            {
                protocol = ModbusProtocolType.TCP;
                return true;
            }

            return false;
        }

        private void ShowAllRows()
        {
            SetControlsVisible(true, _allFields);
        }

        private void ClearAllFields()
        {
            txt_SlaveID.Text = "";
            txt_Parity.Text = "";
            txt_BaudRate.Text = "";
            txt_DataBit.Text = "";
            txt_StopBit.Text = "";
            txt_ServerIP.Text = "";
            txt_PortNo.Text = "";
            chk_Client.Checked = false;
            chk_Server.Checked = false;

            cmb_Protocol.SelectedIndexChanged -= cmb_Protocol_SelectedIndexChanged;
            cmb_Protocol.SelectedIndex = -1;
            cmb_Protocol.SelectedIndexChanged += cmb_Protocol_SelectedIndexChanged;
        }

        #endregion

        #region Device Permission Logic

        private void ApplyDevicePermissions()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            string deviceId = !string.IsNullOrWhiteSpace(config.DevID) ? config.DevID!.Trim().ToUpper() : !string.IsNullOrWhiteSpace(config.DeviceID)
                     ? config.DeviceID!.Trim().ToUpper()
                     : string.Empty;

            if (deviceId == "IRD001")
            {
                // Freeze all Modbus controls for IRD001
                SetControlsEnabled(false, _allFields);
                SetControlsEnabled(false, _plcFields);
                cmb_Protocol.Enabled = false;
                chk_Client.Enabled = false;
                chk_Server.Enabled = false;
            }
            else if (deviceId == "ET3300")
            {
                SetControlsEnabled(false, _allFields);
                SetControlsEnabled(false, _plcFields);
                cmb_Protocol.Enabled = false;
                chk_Client.Enabled = false;
                chk_Server.Enabled = false;
            }
            else
            {
                cmb_Protocol.Enabled = true;
                SetControlsEnabled(true, _plcFields);
                ApplyProtocolBasedPermissions();
            }
        }

        private void ApplyProtocolBasedPermissions()
        {
            if (cmb_Protocol.SelectedItem is not ModbusProtocolType protocol) return;

            SetControlsEnabled(false, _allFields);

            switch (protocol)
            {
                case ModbusProtocolType.RTU:
                    SetControlsVisible(true, _rtuFields);
                    SetControlsVisible(true, _clientServerFields);
                    SetControlsEnabled(false, _tcpFields);
                    SetControlsEnabled(true, _rtuFields);
                    // The whole group, not just the two boxes: they sit inside
                    // panel_ClientServer, which SetControlsEnabled(false, _allFields) above has
                    // just disabled. A checkbox inside a disabled panel stays greyed out and
                    // cannot be clicked, which is why Mode could never be changed.
                    SetControlsEnabled(true, _clientServerFields);
                    break;

                case ModbusProtocolType.TCP:
                    SetControlsVisible(true, _tcpFields);
                    SetControlsEnabled(false, _rtuFields);
                    SetControlsEnabled(false, _clientServerFields);
                    SetControlsEnabled(true, _tcpFields);
                    break;

                case ModbusProtocolType.RTU_TCP:
                    SetControlsVisible(true, _rtuFields);
                    SetControlsVisible(true, _tcpFields);
                    SetControlsVisible(true, _clientServerFields);
                    SetControlsEnabled(true, _rtuFields);
                    SetControlsEnabled(true, _tcpFields);
                    // The whole group, not just the two boxes: they sit inside
                    // panel_ClientServer, which SetControlsEnabled(false, _allFields) above has
                    // just disabled. A checkbox inside a disabled panel stays greyed out and
                    // cannot be clicked, which is why Mode could never be changed.
                    SetControlsEnabled(true, _clientServerFields);
                    break;

            }
        }

        #endregion

        #region PLC Configuration

        /// <summary>The device polls at most four PLCs, so the dropdown offers one to four.</summary>
        private const int MaxPlcCount = 4;

        /// <summary>Function-code entries each PLC can hold - one read per entry.</summary>
        private const int EntriesPerPlc = PlcConfiguration.MaxEntries;

        /// <summary>One cycle covers every request below, so the device will not poll faster than this.</summary>
        private const int MinIntervalMs = 150;

        /// <summary>How many registers the device can read across all PLCs in one cycle.</summary>
        private const int MaxTotalRegisters = 100;

        /// <summary>The row of the outer layout holding the PLC grid, so it can shrink along with it.</summary>
        private const int PlcGridRow = 11;

        /// <summary>
        /// The four PLC memory areas, in the order they appear under every PLC. Each row carries the
        /// area's function code, where it starts and how many addresses it holds; these are the
        /// values a row starts with when the device reports nothing for it.
        /// </summary>
        private sealed record PlcArea(string Name, string FunctionCode, string StartAddress, string AddressCount);

        private static readonly PlcArea[] Areas =
        {
            new PlcArea("X inputs", "02", "101025", "378"),
            new PlcArea("Y outputs", "01", "001281", "378"),
            new PlcArea("M bits", "01", "002049", "4096"),
            new PlcArea("D registers", "03", "404097", "4096")
        };

        private const float HeaderRowHeight = 26F;
        /// <summary>A blank row before each PLC, so the blocks read as separate units.</summary>
        private const float PlcGapHeight = 14F;
        private const float EntryRowHeight = 30F;

        /// <summary>
        /// A little room under the last row. Without it the frame scrolls one pixel short and the
        /// bottom row of the last PLC stays clipped however far the bar is dragged.
        /// </summary>
        private const int PlcGridBottomPad = 8;

        /// <summary>
        /// Marks a box the operator may read but not change. SetControlsEnabled turns ReadOnly off
        /// for every text box it is given, which was undoing the function code's own lock.
        /// </summary>
        private const string FixedField = "fixed";

        /// <summary>One PLC on screen: its bulb, slave id, and the four reads it performs.</summary>
        private sealed class PlcRowControls
        {
            public Panel Led = null!;
            public Label Caption = null!;
            public Label SlaveCaption = null!;
            public TextBox SlaveId = null!;
            public Label[] EntryCaption = null!;
            public TextBox[] FunctionCode = null!;
            public TextBox[] StartAddress = null!;
            public TextBox[] Registers = null!;
        }

        /// <summary>
        /// Holds the PLC grid at a fixed height with its own scroll bar. Four PLCs of four areas is
        /// over six hundred pixels of rows, which would otherwise push the rest of the page down.
        /// </summary>
        private Panel _plcScroll = null!;

        /// <summary>How tall the scrolling frame is, whatever the number of PLCs inside it.</summary>
        private const int PlcScrollHeight = 300;

        private PlcRowControls[] _plcRows = null!;
        private Control[] _plcFields = null!;

        /// <summary>
        /// Set while the page is being filled from the device, so the handlers that normally record
        /// an operator's edit do not write the device's own values back as though they were changes.
        /// </summary>
        private bool _loadingPlc;

        /// <summary>
        /// Builds the PLC grid: a header row, then for every PLC a row carrying its bulb and slave
        /// id followed by one row per function-code entry. Built here rather than in the designer
        /// because it is four PLCs times four entries - over fifty controls that only differ by
        /// index.
        /// </summary>
        private void InitializePlcControls()
        {
            _loadingPlc = true;

            // Move the grid inside a scrolling frame, in the cell the grid itself used to occupy.
            if (_plcScroll == null)
            {
                _plcScroll = new Panel { AutoScroll = true, Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
                TableLayoutPanelCellPosition cell = tableLayoutPanel1.GetPositionFromControl(plcGrid);
                tableLayoutPanel1.Controls.Remove(plcGrid);
                tableLayoutPanel1.Controls.Add(_plcScroll, cell.Column, cell.Row);
                tableLayoutPanel1.SetColumnSpan(_plcScroll, 6);
                _plcScroll.Controls.Add(plcGrid);
                plcGrid.Dock = DockStyle.Top;
            }

            plcGrid.SuspendLayout();
            plcGrid.Controls.Clear();
            plcGrid.ColumnStyles.Clear();
            plcGrid.RowStyles.Clear();

            // One column per heading, so every box sits under the words that name it.
            plcGrid.ColumnCount = 6;
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30F));   // bulb
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));   // PLC n
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));    // slave id
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));    // function code
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));    // start address
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));    // registers

            plcGrid.RowCount = 1 + (MaxPlcCount * (1 + EntriesPerPlc));
            plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, HeaderRowHeight));

            plcGrid.Controls.Add(ColumnHeader("Slave ID"), 2, 0);
            plcGrid.Controls.Add(ColumnHeader("Function Code"), 3, 0);
            plcGrid.Controls.Add(ColumnHeader("Start Address"), 4, 0);
            plcGrid.Controls.Add(ColumnHeader("No. of Registers"), 5, 0);

            _plcRows = new PlcRowControls[MaxPlcCount];
            var fields = new List<Control> { Lbl_Interval, txt_Interval, Lbl_PlcCount, cmb_PlcCount };

            for (int plc = 0; plc < MaxPlcCount; plc++)
            {
                int row = 1 + (plc * (1 + EntriesPerPlc));   // the gap row; the PLC starts just below
                var controls = new PlcRowControls
                {
                    Led = Bulb(),
                    Caption = RowLabel($"PLC {plc + 1}", ContentAlignment.MiddleLeft),
                    SlaveCaption = RowLabel(string.Empty, ContentAlignment.MiddleRight),
                    SlaveId = EntryBox(4),
                    EntryCaption = new Label[EntriesPerPlc],
                    FunctionCode = new TextBox[EntriesPerPlc],
                    StartAddress = new TextBox[EntriesPerPlc],
                    Registers = new TextBox[EntriesPerPlc]
                };

                plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, PlcGapHeight));

                // Bulb, name and slave id share the first area row, so the slave id sits opposite
                // the function codes instead of on a line of its own.
                plcGrid.Controls.Add(controls.Led, 0, row + 1);
                plcGrid.Controls.Add(controls.Caption, 1, row + 1);
                plcGrid.Controls.Add(controls.SlaveId, 2, row + 1);

                fields.AddRange(new Control[] { controls.Caption, controls.SlaveCaption, controls.SlaveId });

                for (int entry = 0; entry < EntriesPerPlc; entry++)
                {
                    controls.EntryCaption[entry] = RowLabel(string.Empty, ContentAlignment.MiddleLeft);
                    controls.FunctionCode[entry] = EntryBox(24);
                    controls.FunctionCode[entry].ReadOnly = true;
                    controls.FunctionCode[entry].TabStop = false;
                    controls.FunctionCode[entry].BackColor = Color.FromArgb(240, 240, 240);
                    controls.FunctionCode[entry].Tag = FixedField;
                    controls.StartAddress[entry] = EntryBox(8);
                    controls.Registers[entry] = EntryBox(4);

                    int entryRow = row + 1 + entry;
                    plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, EntryRowHeight));
                    plcGrid.Controls.Add(controls.FunctionCode[entry], 3, entryRow);
                    plcGrid.Controls.Add(controls.StartAddress[entry], 4, entryRow);
                    plcGrid.Controls.Add(controls.Registers[entry], 5, entryRow);

                    fields.AddRange(new Control[]
                    {
                        controls.EntryCaption[entry], controls.FunctionCode[entry],
                        controls.StartAddress[entry], controls.Registers[entry]
                    });
                }

                controls.SlaveId.Text = (plc + 1).ToString();

                _plcRows[plc] = controls;
            }

            _plcFields = fields.ToArray();

            // Nothing left to show there now that the running total has gone.
            plcTotalPanel.Visible = false;

            cmb_PlcCount.Items.Clear();
            for (int count = 1; count <= MaxPlcCount; count++)
            {
                cmb_PlcCount.Items.Add(count);
            }
            cmb_PlcCount.SelectedItem = 1;

            plcGrid.ResumeLayout(true);
            _loadingPlc = false;

            ShowPlcRows(1);
            UpdatePlcTotal();
        }

        /// <summary>
        /// How a function code reads in its box: the area it belongs to and the code itself, for
        /// example "X inputs (02)". Only the number is kept in the model and sent to the device.
        /// </summary>
        private static string ShowCode(PlcArea area, string code) =>
            string.IsNullOrWhiteSpace(code) ? "" : $"{area.Name} ({code})";

        /// <summary>Pulls the code back out of "X inputs (02)". Empty when the box holds no number.</summary>
        private static string ReadCode(string text)
        {
            Match digits = Regex.Match(text ?? "", "[0-9]+");
            return digits.Success ? digits.Value : "";
        }

        private Label ColumnHeader(string text) => new Label
        {
            Anchor = AnchorStyles.None,
            AutoSize = true,
            Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point),
            Text = text
        };

        private Label RowLabel(string text, ContentAlignment align) => new Label
        {
            Anchor = align == ContentAlignment.MiddleRight ? AnchorStyles.Right : AnchorStyles.Left,
            AutoSize = true,
            Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point),
            Margin = new Padding(3, 6, 3, 0),
            Text = text
        };

        private TextBox EntryBox(int maxLength)
        {
            var box = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point),
                Margin = new Padding(3, 3, 8, 3),
                MaxLength = maxLength
            };
            box.TextChanged += PlcField_TextChanged;
            return box;
        }

        private Panel Bulb()
        {
            var led = new Panel
            {
                Anchor = AnchorStyles.None,
                BackColor = BackColor,
                Size = new Size(14, 14),
                Tag = Color.Gray
            };
            led.Paint += PlcLed_Paint;
            return led;
        }

        /// <summary>How many PLCs the operator has chosen, which is how many blocks are on screen.</summary>
        private int SelectedPlcCount => cmb_PlcCount.SelectedItem is int count ? count : 1;

        /// <summary>
        /// Shows the first <paramref name="count"/> PLC blocks and closes up the rest, so the
        /// section is exactly as tall as the number of PLCs in use.
        /// </summary>
        private void ShowPlcRows(int count)
        {
            count = Math.Clamp(count, 1, MaxPlcCount);

            plcGrid.SuspendLayout();

            for (int plc = 0; plc < _plcRows.Length; plc++)
            {
                bool show = plc < count;
                PlcRowControls row = _plcRows[plc];
                int first = 1 + (plc * (1 + EntriesPerPlc));

                // The bulb is sized again on the way back: a collapsed row squashes it to nothing
                // and showing the row does not restore it, which left a line instead of a circle.
                if (show)
                {
                    row.Led.Size = new Size(14, 14);
                }

                row.Led.Visible = show;
                row.Caption.Visible = show;
                row.SlaveCaption.Visible = show;
                row.SlaveId.Visible = show;
                plcGrid.RowStyles[first].Height = show ? PlcGapHeight : 0F;

                for (int entry = 0; entry < EntriesPerPlc; entry++)
                {
                    row.EntryCaption[entry].Visible = show;
                    row.FunctionCode[entry].Visible = show;
                    row.StartAddress[entry].Visible = show;
                    row.Registers[entry].Visible = show;
                    plcGrid.RowStyles[first + 1 + entry].Height = show ? EntryRowHeight : 0F;
                }
            }

            float gridHeight = HeaderRowHeight + (count * (PlcGapHeight + (EntriesPerPlc * EntryRowHeight)));
            plcGrid.Height = (int)gridHeight + PlcGridBottomPad;

            // The frame keeps its height and scrolls when the grid is taller, so the sections below
            // the PLC list stay where they are however many PLCs are shown.
            tableLayoutPanel1.RowStyles[PlcGridRow].Height = Math.Min(gridHeight, PlcScrollHeight) + 4F;

            // The page is the one that has to make room. Left at its old height the table clips its
            // own last row, and on a short window the bottom PLC then cannot be scrolled to at all:
            // growing it hands the overflow to the page's own scroll bar.
            tableLayoutPanel1.Height = tableLayoutPanel1.PreferredSize.Height;

            plcGrid.ResumeLayout(true);
        }

        /// <summary>Fills the PLC section from the device's reply.</summary>
        private void LoadPlcConfiguration(SignalConfigurationModel config)
        {
            _loadingPlc = true;

            txt_Interval.Text = config.ModbusInterval ?? "";

            for (int plc = 0; plc < _plcRows.Length; plc++)
            {
                PlcConfiguration source = config.Plcs[plc];
                PlcRowControls row = _plcRows[plc];
                row.SlaveId.Text = Fallback(source.SlaveId, (plc + 1).ToString());

                for (int entry = 0; entry < EntriesPerPlc; entry++)
                {
                    PlcEntry value = source.Entries[entry];
                    PlcArea area = Areas[entry];

                    // What the device holds is what the page shows. The area values - X 02 /
                    // 101025 / 378, Y 01 / 001281 / 378, M 01 / 002049 / 4096, D 03 / 404097 /
                    // 4096 - are only a starting point for a field the device left empty, so a
                    // saved address like 101024 comes back as 101024 and not as the default.
                    // Fixed by the area, whatever the device reports, so the code the operator
                    // sees is the code that goes back out.
                    row.FunctionCode[entry].Text = ShowCode(area, area.FunctionCode);
                    row.StartAddress[entry].Text = Fallback(value.StartAddress, area.StartAddress);
                    row.Registers[entry].Text = Fallback(value.RegisterCount, area.AddressCount);
                }
            }

            // A device that reports no count still says how many it uses by which blocks carry
            // values; falling back to one keeps empty blocks off the screen.
            int count = int.TryParse(config.PlcCount, out int reported) && reported > 0
                ? Math.Clamp(reported, 1, MaxPlcCount)
                : Math.Max(1, config.Plcs.Count(HasValues));

            cmb_PlcCount.SelectedItem = count;

            _loadingPlc = false;

            ShowPlcRows(count);
            UpdatePlcTotal();
            SetPlcStatus(config.Plcs.Select(plc => plc.Status).ToArray());
        }

        private static string Fallback(string? reported, string standard) =>
            string.IsNullOrWhiteSpace(reported) ? standard : reported;

        private static bool HasValues(PlcConfiguration plc) =>
            !string.IsNullOrWhiteSpace(plc.SlaveId) || plc.Entries.Any(entry => entry.HasValues);

        private void cmb_PlcCount_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadingPlc)
            {
                return;
            }

            ShowPlcRows(SelectedPlcCount);
            CapturePlcConfiguration();
        }

        private void PlcField_TextChanged(object? sender, EventArgs e) => CapturePlcConfiguration();

        /// <summary>Records what is on screen, so Update sends what the operator can see.</summary>
        private void CapturePlcConfiguration()
        {
            if (_loadingPlc)
            {
                return;
            }

            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }

            config.ModbusInterval = txt_Interval.Text;
            config.PlcCount = SelectedPlcCount.ToString();

            for (int plc = 0; plc < _plcRows.Length; plc++)
            {
                PlcConfiguration target = config.Plcs[plc];
                PlcRowControls row = _plcRows[plc];
                target.SlaveId = row.SlaveId.Text;

                for (int entry = 0; entry < EntriesPerPlc; entry++)
                {
                    PlcEntry value = target.Entries[entry];
                    value.FunctionCode = ReadCode(row.FunctionCode[entry].Text);
                    value.StartAddress = row.StartAddress[entry].Text;
                    value.RegisterCount = row.Registers[entry].Text;
                }
            }

            UpdatePlcTotal();
        }

        /// <summary>
        /// Registers asked for across every entry of every PLC on screen - that is what one poll
        /// cycle costs, and what the device's limit applies to.
        /// </summary>
        private int TotalRegisters()
        {
            int total = 0;

            for (int plc = 0; plc < SelectedPlcCount && plc < _plcRows.Length; plc++)
            {
                foreach (TextBox box in _plcRows[plc].Registers)
                {
                    if (int.TryParse(box.Text, out int registers))
                    {
                        total += registers;
                    }
                }
            }

            return total;
        }

        /// <summary>
        /// The running total and the hundred-register limit were dropped: an area holds up to 4096
        /// addresses, so a row on its own exceeds that limit and every save would have been refused.
        /// </summary>
        private void UpdatePlcTotal()
        {
        }

        /// <summary>
        /// Checks the PLC settings before an update goes out. Returns false, with the message to
        /// show, when the operator has to correct something.
        /// </summary>
        public bool ValidatePlcConfiguration(out string message)
        {
            message = string.Empty;

            if (IsDisposed || Disposing || _plcRows == null)
            {
                return true;
            }

            string interval = txt_Interval.Text;
            if (!string.IsNullOrWhiteSpace(interval)
                && (!int.TryParse(interval, out int milliseconds) || milliseconds < MinIntervalMs))
            {
                message = $"Interval must be a number of at least {MinIntervalMs} ms";
                return false;
            }

            // The slave id names the PLC's key in the save packet, so it has to be there, has to
            // be a Modbus address, and has to be the only one of its kind: two PLCs sharing an id
            // would write over each other on the device.
            var seen = new Dictionary<string, int>();

            for (int plc = 0; plc < SelectedPlcCount && plc < _plcRows.Length; plc++)
            {
                string slave = _plcRows[plc].SlaveId.Text.Trim();

                if (string.IsNullOrWhiteSpace(slave))
                {
                    message = $"PLC {plc + 1}: Slave ID is required";
                    return false;
                }

                if (!int.TryParse(slave, out int address) || address < 1 || address > 247)
                {
                    message = $"PLC {plc + 1}: Slave ID must be a number between 1 and 247";
                    return false;
                }

                if (seen.TryGetValue(slave, out int first))
                {
                    message = $"Slave ID {slave} is used by PLC {first + 1} and PLC {plc + 1}. Each PLC needs its own.";
                    return false;
                }

                seen[slave] = plc;
            }

            // The function code is no longer checked here. Whatever the box holds is sent and the
            // device decides: the check refused the whole save - start addresses and all - over a
            // code it could not read, which was worse than letting the device answer for itself.

            return true;
        }

        #endregion

        #region PLC status bulbs

        /// <summary>
        /// Colours the bulbs from the texts the device reports - ON, OFF, EXC, WAIT or "-" - one per
        /// PLC. Rows beyond what the device sent are left grey.
        /// </summary>
        public void SetPlcStatus(IReadOnlyList<string?> statuses)
        {
            if (IsDisposed || Disposing || _plcRows == null)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetPlcStatus(statuses)));
                return;
            }

            for (int plc = 0; plc < _plcRows.Length; plc++)
            {
                string? text = statuses != null && plc < statuses.Count ? statuses[plc] : null;
                _plcRows[plc].Led.Tag = StatusColour(text);
                _plcRows[plc].Led.Invalidate();
            }
        }

        /// <summary>Greys every bulb, for when no device is connected.</summary>
        public void ClearPlcStatus() => SetPlcStatus(Array.Empty<string?>());

        /// <summary>Paints the bulb: a filled circle in the status colour, with a soft outline.</summary>
        private static void PlcLed_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel led)
            {
                return;
            }

            Color colour = led.Tag is Color stored ? stored : Color.Gray;
            var circle = new Rectangle(0, 0, led.Width - 1, led.Height - 1);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var fill = new SolidBrush(colour);
            using var edge = new Pen(ControlPaint.Dark(colour, 0.2f));
            e.Graphics.FillEllipse(fill, circle);
            e.Graphics.DrawEllipse(edge, circle);
        }

        private static Color StatusColour(string? status) => (status ?? "").Trim().ToUpperInvariant() switch
        {
            "ON" => Color.LimeGreen,        // answering, data fresh
            "OFF" => Color.Red,             // no answer, bad reply, or data older than the stale time
            "EXC" => Color.Orange,          // answers but rejects the request
            _ => Color.Gray                 // WAIT, "-", or nothing reported yet
        };

        #endregion

        #region Events

        private void cmb_Protocol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmb_Protocol.SelectedItem is not ModbusProtocolType protocol) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            config.ModbusProtocol = protocol.ToString();

            ShowAllRows();

            ApplyDevicePermissions();
        }

        private void chk_Client_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateModeValue();
        }

        private void chk_Server_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateModeValue();
        }

        private void UpdateModeValue()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            bool client = chk_Client.Checked;
            bool server = chk_Server.Checked;

            if (client && server)
            {
                config.ChkMode = 3;
            }
            else if (client)
            {
                config.ChkMode = 1;
            }
            else if (server)
            {
                config.ChkMode = 2;
            }
            else config.ChkMode = 0;
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox textBox) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            if (!textBox.Enabled) return;

            if (textBox == txt_SlaveID) config.SlaveID = textBox.Text;
            else if (textBox == txt_Parity) config.Parity = textBox.Text;
            else if (textBox == txt_BaudRate) config.BaudRate = textBox.Text;
            else if (textBox == txt_DataBit) config.DataBit = textBox.Text;
            else if (textBox == txt_StopBit) config.StopBit = textBox.Text;
            else if (textBox == txt_ServerIP) config.ModbusServerIP = textBox.Text;
            else if (textBox == txt_PortNo) config.ModbusPortNo = textBox.Text;
        }

        #endregion

        #region Helpers

        private void SetControlsVisible(bool visible, params Control[] controls)
        {
            foreach (var control in controls)
            {
                control.Visible = visible;
            }
        }

        private void SetControlsEnabled(bool enabled, params Control[]? controls)
        {
            if (controls == null) return;
            foreach (var control in controls)
            {
                control.Enabled = enabled;

                // If control is a TextBox, also set ReadOnly and background color to indicate frozen state
                if (control is TextBox tb)
                {
                    if (!enabled || Equals(tb.Tag, FixedField))
                    {
                        tb.ReadOnly = true;
                        tb.BackColor = Color.FromArgb(240, 240, 240);
                    }
                    else
                    {
                        tb.ReadOnly = false;
                        tb.BackColor = Color.White;
                    }
                }
            }
        }

        #endregion
    }
}