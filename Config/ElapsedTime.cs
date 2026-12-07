using Device_Config_Tool.Models;
using Device_Config_Tool.Service;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    public partial class ElapsedTime : UserControl
    {
        // Filled in the Load event, not the constructor, so they are null until the page first
        // loads; every use checks for that.
        private TextBox[]? _ch1Fields;
        private TextBox[]? _ch2Fields;
        private TextBox[]? _allFields;

        public ElapsedTime()
        {
            InitializeComponent();
        }

        private void ElapsedTime_Load(object sender, EventArgs e)
        {
            cmbProtocol.Items.Clear();
            cmbProtocol.Items.Add("CH1");
            cmbProtocol.Items.Add("CH2");
            cmbProtocol.Items.Add("CH1/CH2");

            InitializeFieldGroups();
            WireEvents();
            LoadElapsedInfo();
        }

        private void InitializeFieldGroups()
        {
            _ch1Fields = new TextBox[]
            {
                edit_BuzzTime,
                edit_ElapsedTime,
                edit_NonBuzzStTime,
                edit_NonBuzzEndTime,
                edit_ContinousBuzz
            };

            _ch2Fields = new TextBox[]
            {
                edit_BuzzTimeCold,
                edit_ElapsedTimeCold,
                edit_NonBuzzStTimeCold,
                edit_NonBuzzEndTimeCold,
                edit_ContinousBuzzCold
            };

            _allFields = new TextBox[]
            {
                edit_BuzzTime,
                edit_ElapsedTime,
                edit_NonBuzzStTime,
                edit_NonBuzzEndTime,
                edit_ContinousBuzz,
                edit_BuzzTimeCold,
                edit_ElapsedTimeCold,
                edit_NonBuzzStTimeCold,
                edit_NonBuzzEndTimeCold,
                edit_ContinousBuzzCold
            };
        }

        public void LoadElapsedInfo()
        {
            // Reached from the device thread via condition(); a page disposed on sign-out
            // must not be written to.
            if (IsDisposed || Disposing)
            {
                return;
            }

            if (_allFields == null) return;

            ShowAllRows();

            var config = USB_communication.signalConfiguration;

            if (config == null)
            {
                ClearAllFields();
                SetReadOnly(true, _allFields);
                return;
            }

            // Load CH1
            edit_BuzzTime.Text = config.BuzzTime ?? "";
            edit_ElapsedTime.Text = config.ElapsedTime ?? "";
            edit_NonBuzzStTime.Text = config.NonBuzzStTime ?? "";
            edit_NonBuzzEndTime.Text = config.NonBuzzEndTime ?? "";
            edit_ContinousBuzz.Text = config.ContinousBuzz ?? "";

            // Load CH2
            edit_BuzzTimeCold.Text = config.BuzzTimeCold ?? "";
            edit_ElapsedTimeCold.Text = config.ElapsedTimeCold ?? "";
            edit_NonBuzzStTimeCold.Text = config.NonBuzzStCold ?? "";
            edit_NonBuzzEndTimeCold.Text = config.NonBuzzEndCold ?? "";
            edit_ContinousBuzzCold.Text = config.ContinousBuzzCold ?? "";

            cmbProtocol.SelectedIndexChanged -= CmbProtocol_Selected;

            if (!string.IsNullOrEmpty(config.Protocol))
            {
                int index = cmbProtocol.Items.IndexOf(config.Protocol);
                cmbProtocol.SelectedIndex = index >= 0 ? index : -1;
            }
            else
            {
                cmbProtocol.SelectedIndex = -1;
            }

            cmbProtocol.SelectedIndexChanged += CmbProtocol_Selected;

            ApplyDevicePermissions();
        }

        private void ApplyDevicePermissions()
        {
            if (_allFields == null || _ch1Fields == null || _ch2Fields == null) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            string deviceId = !string.IsNullOrWhiteSpace(config.DevID) ? config.DevID!.Trim().ToUpper() : !string.IsNullOrWhiteSpace(config.DeviceID)
                     ? config.DeviceID!.Trim().ToUpper()
                     : string.Empty;

            if (deviceId == "IRD001")
            {
                // Freeze all fields for IRD001 (disable + read-only)
                SetReadOnly(true, _allFields);
                SetEnabled(false, _allFields);
                cmbProtocol.Enabled = false;
            }
            else if (deviceId == "ET3300")
            {
                SetReadOnly(true, _allFields);
                SetEnabled(false, _allFields);
                cmbProtocol.Enabled = false;
            }
            else
            {
                // Enable all fields and apply protocol-specific permissions
                SetEnabled(true, _allFields);
                cmbProtocol.Enabled = true;
                ApplyProtocolPermissions();
            }
        }

        private void ApplyProtocolPermissions()
        {
            if (_allFields == null || _ch1Fields == null || _ch2Fields == null) return;

            string protocol = cmbProtocol.SelectedItem?.ToString() ?? "";

            switch (protocol)
            {
                case "CH1":
                    SetReadOnly(false, _ch1Fields);
                    SetReadOnly(true, _ch2Fields);
                    break;

                case "CH2":
                    SetReadOnly(false, _ch2Fields);
                    SetReadOnly(true, _ch1Fields);
                    break;

                case "CH1/CH2":
                    SetReadOnly(false, _allFields);
                    break;

                default:
                    SetReadOnly(true, _allFields);
                    break;
            }
        }

        private void CmbProtocol_Selected(object? sender, EventArgs e)
        {
            if (cmbProtocol.SelectedIndex < 0) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            config.Protocol = cmbProtocol.SelectedItem?.ToString();

            ApplyDevicePermissions();
        }

        private void WireEvents()
        {
            cmbProtocol.SelectedIndexChanged += CmbProtocol_Selected;

            if (_allFields == null) return;

            foreach (var field in _allFields)
            {
                field.TextChanged += TextBox_TextChanged;
            }
        }

        private void SetReadOnly(bool readOnly, params TextBox[] fields)
        {
            Color readOnlyColor = Color.FromArgb(240, 240, 240);
            Color editableColor = Color.White;

            foreach (var field in fields)
            {
                field.ReadOnly = readOnly;
                field.BackColor = readOnly ? readOnlyColor : editableColor;
            }
        }

        private void SetEnabled(bool enabled, params TextBox[] fields)
        {
            foreach (var field in fields)
            {
                field.Enabled = enabled;
                if (!enabled)
                {
                    field.ReadOnly = true;
                    field.BackColor = Color.FromArgb(240, 240, 240);
                }
                else
                {
                    field.ReadOnly = false;
                    field.BackColor = Color.White;
                }
            }
        }

        private void ShowAllRows()
        {
            Lbl_BuzzTime.Visible = true;
            Lbl_ElapsedTime.Visible = true;
            Lbl_NonBuzzStTime.Visible = true;
            Lbl_NonBuzzEndTime.Visible = true;
            Lbl_ContinousBuzz.Visible = true;
            Lbl_BuzzTimeCold.Visible = true;
            Lbl_ElapsedTimeCold.Visible = true;
            Lbl_NonBuzzStTimeCold.Visible = true;
            Lbl_NonBuzzEndTimeCold.Visible = true;
            Lbl_ContinousBuzzCold.Visible = true;
        }

        private void ClearAllFields()
        {
            if (_allFields == null) return;

            foreach (var field in _allFields)
            {
                field.Text = "";
            }
            cmbProtocol.SelectedIndexChanged -= CmbProtocol_Selected;
            cmbProtocol.SelectedIndex = -1;
            cmbProtocol.SelectedIndexChanged += CmbProtocol_Selected;
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_allFields == null) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;
            if (sender is not TextBox textBox) return;
            if (textBox.ReadOnly) return;

            if (textBox == edit_BuzzTime) config.BuzzTime = textBox.Text;
            else if (textBox == edit_ElapsedTime) config.ElapsedTime = textBox.Text;
            else if (textBox == edit_NonBuzzStTime) config.NonBuzzStTime = textBox.Text;
            else if (textBox == edit_NonBuzzEndTime) config.NonBuzzEndTime = textBox.Text;
            else if (textBox == edit_ContinousBuzz) config.ContinousBuzz = textBox.Text;
            else if (textBox == edit_BuzzTimeCold) config.BuzzTimeCold = textBox.Text;
            else if (textBox == edit_ElapsedTimeCold) config.ElapsedTimeCold = textBox.Text;
            else if (textBox == edit_NonBuzzStTimeCold) config.NonBuzzStCold = textBox.Text;
            else if (textBox == edit_NonBuzzEndTimeCold) config.NonBuzzEndCold = textBox.Text;
            else if (textBox == edit_ContinousBuzzCold) config.ContinousBuzzCold = textBox.Text;
        }
    }
}