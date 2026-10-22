using Device_Config_Tool.Models;
using Device_Config_Tool.Service;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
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

        /// <summary>One cycle covers every request below, so the device will not poll faster than this.</summary>
        private const int MinIntervalMs = 150;

        /// <summary>How many registers the device can read across all PLCs in one cycle.</summary>
        private const int MaxTotalRegisters = 100;

        /// <summary>The row of the outer layout holding the PLC grid, so it can shrink along with it.</summary>
        private const int PlcGridRow = 11;

        private (Label Caption, TextBox SlaveId, ComboBox FnCode, TextBox Start, TextBox Registers)[] _plcRows;
        private Control[] _plcFields;

        /// <summary>
        /// Set while the page is being filled from the device, so the handlers that normally record
        /// an operator's edit do not write the device's own values back as though they were changes.
        /// </summary>
        private bool _loadingPlc;

        private void InitializePlcControls()
        {
            _plcRows = new[]
            {
                (Lbl_Plc1, txt_Plc1_SlaveId, cmb_Plc1_FnCode, txt_Plc1_Start, txt_Plc1_Registers),
                (Lbl_Plc2, txt_Plc2_SlaveId, cmb_Plc2_FnCode, txt_Plc2_Start, txt_Plc2_Registers),
                (Lbl_Plc3, txt_Plc3_SlaveId, cmb_Plc3_FnCode, txt_Plc3_Start, txt_Plc3_Registers),
                (Lbl_Plc4, txt_Plc4_SlaveId, cmb_Plc4_FnCode, txt_Plc4_Start, txt_Plc4_Registers)
            };

            _plcLeds = new[] { led_Plc1, led_Plc2, led_Plc3, led_Plc4 };
            foreach (Panel led in _plcLeds)
            {
                // Drawn rather than clipped to a circle with a Region: a region follows the screen
                // scaler badly and is ignored when the page is captured, so the bulb came out square.
                led.BackColor = BackColor;
                led.Tag = Color.Gray;
                led.Paint += PlcLed_Paint;
            }

            var fields = new List<Control> { Lbl_Interval, txt_Interval, Lbl_PlcCount, cmb_PlcCount };
            foreach (var row in _plcRows)
            {
                fields.AddRange(new Control[] { row.Caption, row.SlaveId, row.FnCode, row.Start, row.Registers });
            }
            _plcFields = fields.ToArray();

            _loadingPlc = true;

            cmb_PlcCount.Items.Clear();
            for (int count = 1; count <= MaxPlcCount; count++)
            {
                cmb_PlcCount.Items.Add(count);
            }
            cmb_PlcCount.SelectedItem = 1;

            // Named with the register range each one reads, so the operator can see which block
            // the Start Address beside it belongs to.
            int widest = FunctionCodes.Max(item => TextRenderer.MeasureText(item.ToString(), Font).Width);

            foreach (var row in _plcRows)
            {
                row.FnCode.Items.Clear();
                row.FnCode.Items.AddRange(FunctionCodes);

                // The column is narrower than the longest entry on a small screen, so the closed box
                // would clip it. Widening the list itself keeps every entry readable when it drops.
                row.FnCode.DropDownWidth = widest + SystemInformation.VerticalScrollBarWidth + 8;
            }

            _loadingPlc = false;

            ShowPlcRows(1);
            UpdatePlcTotal();
        }

        /// <summary>
        /// A Modbus function code with the register block it reads. The list shows the name and the
        /// base address; only <see cref="Code"/> is ever sent to the device.
        /// </summary>
        private sealed class FunctionCodeItem
        {
            public FunctionCodeItem(string code, string name, string baseAddress)
            {
                Code = code;
                Name = name;
                BaseAddress = baseAddress;
            }

            public string Code { get; }
            public string Name { get; }
            public string BaseAddress { get; }

            public override string ToString() => $"{Name} {BaseAddress} FC{Code}";
        }

        /// <summary>
        /// The four PLC memory areas, with the register each one starts at and the Modbus function
        /// code that reads it. Y outputs and M bits both use function code 01, so the code alone
        /// cannot say which area a device meant - see <see cref="FindFunctionCode"/>.
        /// </summary>
        private static readonly FunctionCodeItem[] FunctionCodes =
        {
            new FunctionCodeItem("02", "X inputs (X0)", "101025"),
            new FunctionCodeItem("01", "Y outputs (Y0)", "001281"),
            new FunctionCodeItem("01", "M bits (M0)", "002049"),
            new FunctionCodeItem("03", "D registers (D0)", "404097")
        };

        /// <summary>
        /// Finds the entry for what the device reported. The code is matched as a number, so "1"
        /// and "01" both count. Y outputs and M bits share code 01, so the start address decides
        /// between them; without a usable one the first entry with that code is used.
        /// </summary>
        private static FunctionCodeItem? FindFunctionCode(string? code, string? startAddress)
        {
            if (!int.TryParse(code, out int number))
            {
                return null;
            }

            string wanted = number.ToString("00");
            FunctionCodeItem[] matches = FunctionCodes.Where(item => item.Code == wanted).ToArray();

            if (matches.Length <= 1)
            {
                return matches.FirstOrDefault();
            }

            return matches.FirstOrDefault(item => SameAddress(item.BaseAddress, startAddress)) ?? matches[0];
        }

        /// <summary>
        /// Keeps a code the list does not cover. The four entries span codes 01, 02 and 03 only, so
        /// a device reporting anything else would otherwise show a blank box and send an empty code
        /// back on the next save, losing what the device had.
        /// </summary>
        private static FunctionCodeItem? UnlistedFunctionCode(string? code) =>
            int.TryParse(code, out int number) ? new FunctionCodeItem(number.ToString("00"), $"FC{number:00}", "") : null;

        private static bool SameAddress(string baseAddress, string? startAddress) =>
            int.TryParse(startAddress, out int start)
            && int.TryParse(baseAddress, out int wanted)
            && start == wanted;

        /// <summary>How many PLCs the operator has chosen, which is how many rows are on screen.</summary>
        private int SelectedPlcCount => cmb_PlcCount.SelectedItem is int count ? count : 1;

        /// <summary>
        /// Shows the first <paramref name="count"/> rows and closes up the rest, so the section is
        /// exactly as tall as the number of PLCs in use instead of leaving empty rows behind.
        /// </summary>
        private void ShowPlcRows(int count)
        {
            count = Math.Clamp(count, 1, MaxPlcCount);

            plcGrid.SuspendLayout();

            // Row 1 is always on screen, so its height is the live one for this display - the screen
            // scaler has already multiplied it by the time a row is shown or hidden.
            float rowHeight = plcGrid.RowStyles[1].Height;

            // A collapsed row squashes the bulb in it to no height, and showing the row again does
            // not bring the size back - the bulb stayed a one-pixel line. Row 1 is never collapsed,
            // so its bulb still has the right size for this display to copy from.
            Size bulbSize = _plcLeds[0].Size;

            for (int i = 0; i < _plcRows.Length; i++)
            {
                bool show = i < count;
                var row = _plcRows[i];
                if (show)
                {
                    _plcLeds[i].Size = bulbSize;
                }

                _plcLeds[i].Visible = show;
                row.Caption.Visible = show;
                row.SlaveId.Visible = show;
                row.FnCode.Visible = show;
                row.Start.Visible = show;
                row.Registers.Visible = show;
                plcGrid.RowStyles[i + 1].Height = show ? rowHeight : 0F;
            }

            // The outer row has to shrink too, or the space the hidden rows used stays blank.
            tableLayoutPanel1.RowStyles[PlcGridRow].Height = plcGrid.RowStyles[0].Height + (count * rowHeight) + 4F;

            plcGrid.ResumeLayout(true);
        }

        /// <summary>Fills the PLC section from the device's reply.</summary>
        private void LoadPlcConfiguration(SignalConfigurationModel config)
        {
            _loadingPlc = true;

            txt_Interval.Text = config.ModbusInterval ?? "";

            for (int i = 0; i < _plcRows.Length; i++)
            {
                PlcConfiguration plc = config.Plcs[i];
                _plcRows[i].SlaveId.Text = plc.SlaveId ?? "";
                _plcRows[i].Start.Text = plc.StartAddress ?? "";
                _plcRows[i].Registers.Text = plc.RegisterCount ?? "";
                FunctionCodeItem? area = FindFunctionCode(plc.FunctionCode, plc.StartAddress);

                if (area == null && UnlistedFunctionCode(plc.FunctionCode) is FunctionCodeItem unlisted)
                {
                    // Shown so the operator can see what the device reported, and so a save sends
                    // that code back unchanged rather than an empty one.
                    _plcRows[i].FnCode.Items.Add(unlisted);
                    area = unlisted;
                }

                _plcRows[i].FnCode.SelectedItem = area;
            }

            // A device that reports no count still says how many it uses by which entries carry
            // values; falling back to one keeps three empty rows off the screen.
            int count = int.TryParse(config.PlcCount, out int reported) && reported > 0
                ? Math.Clamp(reported, 1, MaxPlcCount)
                : Math.Max(1, config.Plcs.Count(HasValues));

            cmb_PlcCount.SelectedItem = count;

            _loadingPlc = false;

            ShowPlcRows(count);
            UpdatePlcTotal();
            SetPlcStatus(config.Plcs.Select(plc => plc.Status).ToArray());
        }

        private static bool HasValues(PlcConfiguration plc) =>
            !string.IsNullOrWhiteSpace(plc.SlaveId)
            || !string.IsNullOrWhiteSpace(plc.FunctionCode)
            || !string.IsNullOrWhiteSpace(plc.StartAddress)
            || !string.IsNullOrWhiteSpace(plc.RegisterCount);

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

        private void PlcField_Changed(object? sender, EventArgs e) => CapturePlcConfiguration();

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

            for (int i = 0; i < _plcRows.Length; i++)
            {
                PlcConfiguration plc = config.Plcs[i];
                plc.SlaveId = _plcRows[i].SlaveId.Text;
                plc.FunctionCode = (_plcRows[i].FnCode.SelectedItem as FunctionCodeItem)?.Code ?? "";
                plc.StartAddress = _plcRows[i].Start.Text;
                plc.RegisterCount = _plcRows[i].Registers.Text;
            }

            UpdatePlcTotal();
        }

        /// <summary>Registers asked for across the rows on screen; hidden rows do not count.</summary>
        private int TotalRegisters()
        {
            int total = 0;
            for (int i = 0; i < SelectedPlcCount && i < _plcRows.Length; i++)
            {
                if (int.TryParse(_plcRows[i].Registers.Text, out int registers))
                {
                    total += registers;
                }
            }
            return total;
        }

        private void UpdatePlcTotal()
        {
            int total = TotalRegisters();
            bool overLimit = total > MaxTotalRegisters;

            Lbl_PlcTotalValue.Text = $"{total} / {MaxTotalRegisters}";

            // Only the figure changes colour; the caption beside it stays plain, so the eye goes to
            // the number that is wrong rather than to a band across the page.
            Lbl_PlcTotalValue.ForeColor = overLimit ? Color.Red : Color.FromArgb(60, 60, 60);

            // The same message the Update refusal gives, shown as soon as the figure goes over, so
            // the operator does not have to press Update to find out why it will not go.
            Lbl_PlcWarning.Visible = overLimit;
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

            if (TotalRegisters() > MaxTotalRegisters)
            {
                message = "Number of Registers is More than 100";
                return false;
            }

            string interval = txt_Interval.Text;
            if (!string.IsNullOrWhiteSpace(interval)
                && (!int.TryParse(interval, out int milliseconds) || milliseconds < MinIntervalMs))
            {
                message = $"Interval must be a number of at least {MinIntervalMs} ms";
                return false;
            }

            return true;
        }

        #endregion

        #region PLC status bulbs

        /// <summary>The bulb in front of each PLC row, grey until the device reports a state.</summary>
        private Panel[] _plcLeds;

        /// <summary>
        /// Colours the bulbs from the texts the device reports - ON, OFF, EXC, WAIT or "-" - one per
        /// row. Rows beyond what the device sent are left grey.
        /// </summary>
        public void SetPlcStatus(IReadOnlyList<string?> statuses)
        {
            if (IsDisposed || Disposing || _plcLeds == null)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetPlcStatus(statuses)));
                return;
            }

            for (int i = 0; i < _plcLeds.Length; i++)
            {
                string? text = statuses != null && i < statuses.Count ? statuses[i] : null;
                _plcLeds[i].Tag = StatusColour(text);
                _plcLeds[i].Invalidate();
            }
        }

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

        /// <summary>Greys every bulb, for when no device is connected.</summary>
        public void ClearPlcStatus() => SetPlcStatus(Array.Empty<string?>());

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
                    if (!enabled)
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