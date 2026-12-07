using Device_Config_Tool.Service;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    public partial class NetworkConfigControl : UserControl
    {
        private TextBox[] _tcpFields;
        private TextBox[] _mqttFields;
        private TextBox[] _wifiFields;
        private TextBox[] _satcomFields;
        private TextBox[] _allFields;
        private TextBox[] _fourGFields;

        public NetworkConfigControl()
        {
            InitializeComponent();
            InitializeFieldGroups();
            InitializeProtocolSelection();
            WireEvents();

            edit_ElpisServer.CheckedChanged += CheckBox_CheckedChanged;
            edit_extServer.CheckedChanged += CheckBox_CheckedChanged;
        }

        [MemberNotNull(nameof(_tcpFields), nameof(_mqttFields), nameof(_wifiFields),
                       nameof(_satcomFields), nameof(_allFields), nameof(_fourGFields))]
        private void InitializeFieldGroups()
        {
            _tcpFields = new TextBox[]
            {
                edit_ServerIP,
                edit_ServerPort
            };

            _mqttFields = new TextBox[]
            {
                edit_MQTTServerIP,
                edit_MQTTPort,
                edit_TopicName,
                edit_Username,
                edit_Password
            };

            _wifiFields = new TextBox[]
            {
                edit_WifiUsername,
                edit_WifiPassword
            };

            _satcomFields = new TextBox[]
            {
                edit_SatcomPostTime,
                edit_SatcomMinSigStr,
                edit_SetOffSetValue
            };

            _allFields = new TextBox[]
            {
                edit_ServerIP,
                edit_ServerPort,
                edit_Username,
                edit_Password,
                edit_MQTTServerIP,
                edit_MQTTPort,
                edit_TopicName,
                edit_WifiUsername,
                edit_WifiPassword,
                edit_SatcomPostTime,
                edit_SatcomMinSigStr,
                edit_FourGPost,
                edit_FourGMinStr,
                edit_SetOffSetValue
            };

            _fourGFields = new TextBox[]
           {
                edit_FourGPost,
                edit_FourGMinStr,
           };
        }

        private void InitializeProtocolSelection()
        {
            cmbProtocol.Items.Clear();

            cmbProtocol.Items.AddRange(new object[]
            {
                "Wifi",
                "TCP",
                "MQTT",
                "TCP/MQTT",
                "TCP/Wifi",
                "TCP/WIFI/4G",
                "TCP/4G"
            });

            if (cmbProtocol.Items.Count > 0)
            {
                cmbProtocol.SelectedIndex = 0;
            }
            cmbProtocol.SelectedIndexChanged += CmbProtocol_SelectedIndexChanged;
        }
        private bool _isLoading = false;
        private void GSMConfigControl_Load(object sender, EventArgs e)
        {
            GsmInfo();
        }

        public void GsmInfo()
        {
            // Reached from the device thread via condition(); a page disposed on sign-out
            // must not be written to.
            if (IsDisposed || Disposing)
            {
                return;
            }

            _isLoading = true;
            var config = USB_communication.signalConfiguration;

            if (config == null)
            {
                ShowAllRows();
                SetReadOnly(false, _allFields);
                _isLoading = false;
                return;
            }
            edit_ElpisServer.Checked = config.ElpisServer == "Yes";
            edit_extServer.Checked = config.ExtServer == "Yes";

            _isLoading = false;

            SetProtocolSafely(config.Protocol);

            SetControlText(edit_ServerIP, config.ServerIP);
            SetControlText(edit_ServerPort, config.ServerPort);
            SetControlText(edit_Username, config.Username);
            SetControlText(edit_Password, config.Password);
            SetControlText(edit_MQTTServerIP, config.ServerIpUrl);
            SetControlText(edit_MQTTPort, config.Port);
            SetControlText(edit_TopicName, config.TopicName);
            SetControlText(edit_WifiUsername, config.WifiUsername);
            SetControlText(edit_WifiPassword, config.WifiPassword);
            SetControlText(edit_SatcomPostTime, config.SatcomPostTime);
            SetControlText(edit_SatcomMinSigStr, config.SatcomMinStr);
            SetControlText(edit_FourGPost, config.FourGPost);
            SetControlText(edit_FourGMinStr, config.FourGMinStr);
            SetControlText(edit_SetOffSetValue, config.SetOffSetValue);

            // Freeze all network fields for IRD001
            string deviceId = !string.IsNullOrWhiteSpace(config.DevID) ? config.DevID!.Trim().ToUpper() : !string.IsNullOrWhiteSpace(config.DeviceID)
                     ? config.DeviceID!.Trim().ToUpper()
                     : string.Empty;

            if (deviceId == "IRD001")
            {
                SetReadOnly(true, _allFields);
                SetEnabled(false, _allFields);
                cmbProtocol.Enabled = false;
                edit_ElpisServer.Enabled = false;
                edit_extServer.Enabled = false;
                _isLoading = false;
                return;
            }


            string protocol = cmbProtocol.SelectedItem?.ToString() ?? "";

            if (IsProtocolMatched())
            {
                ApplyProtocolUI(protocol);
            }
            else
            {
                ShowAllRows();
                SetReadOnly(true, _allFields);
            }
        }

        private void SetProtocolSafely(string? protocol)
        {
            int index = cmbProtocol.Items.IndexOf(protocol);
            if (index < 0)
            {
                index = 0;
            }
            cmbProtocol.SelectedIndex = index;
        }

        private void SetControlText(Control control, string? text)
        {
            if (control == null)
            {
                return;
            }
            control.Text = text ?? "";
        }

        private bool IsProtocolMatched()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null) return false;

            string selected = cmbProtocol.SelectedItem?.ToString() ?? "";
            string configProtocol = config.Protocol ?? "";

            return selected == configProtocol;
        }

        private void CmbProtocol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbProtocol.SelectedIndex < 0) return;

            var config = USB_communication.signalConfiguration;

            if (config == null)
            {
                ShowAllRows();
                SetReadOnly(false, _allFields);
                return;
            }

            string selectedProtocol = cmbProtocol.SelectedItem?.ToString() ?? "";
            config.Protocol = selectedProtocol;

            if (IsProtocolMatched())
            {
                ApplyProtocolUI(selectedProtocol);
            }
            else
            {
                ShowAllRows();
                SetReadOnly(true, _allFields);
            }
        }

        private void WireEvents()
        {
            foreach (var field in _allFields)
            {
                field.TextChanged += TextBox_TextChanged;
            }
        }

        private void ApplyProtocolUI(string protocol)
        {
            if (string.IsNullOrEmpty(protocol))
            {
                return;
            }
            // First hide all rows and set all to readonly
            HideAllRows();
            SetReadOnly(true, _allFields);

            switch (protocol)
            {
                case "Wifi":
                    ShowControls(_wifiFields);
                    SetReadOnly(false, _wifiFields);
                    SetReadOnly(true, _mqttFields);
                    SetReadOnly(true, _fourGFields);
                    SetReadOnly(true, _tcpFields);
                    SetReadOnly(true, _satcomFields);
                    break;

                case "TCP":
                    ShowControls(_tcpFields);
                    SetReadOnly(false, _tcpFields);
                    SetReadOnly(true, _mqttFields);
                    SetReadOnly(true, _wifiFields);
                    SetReadOnly(true, _fourGFields);
                    SetReadOnly(true, _satcomFields);
                    break;

                case "TCP/Wifi":
                    ShowControls(_tcpFields);
                    ShowControls(_wifiFields);
                    SetReadOnly(false, _tcpFields);
                    SetReadOnly(false, _wifiFields);
                    SetReadOnly(true, _mqttFields);
                    SetReadOnly(true, _fourGFields);
                    SetReadOnly(true, _satcomFields);
                    break;

                case "MQTT":
                    ShowControls(_mqttFields);
                    SetReadOnly(false, _mqttFields);
                    SetReadOnly(true, _tcpFields);
                    SetReadOnly(true, _wifiFields);
                    SetReadOnly(true, _fourGFields);
                    SetReadOnly(true, _satcomFields);
                    break;

                case "TCP/MQTT":
                    ShowControls(_tcpFields);
                    ShowControls(_mqttFields);
                    SetReadOnly(false, _tcpFields);
                    SetReadOnly(false, _mqttFields);
                    SetReadOnly(true, _wifiFields);
                    SetReadOnly(true, _fourGFields);
                    SetReadOnly(true, _satcomFields);
                    break;

                case "TCP/WIFI/4G":
                    ShowControls(_tcpFields);
                    ShowControls(_wifiFields);
                    ShowControls(_fourGFields);
                    SetReadOnly(false, _tcpFields);
                    SetReadOnly(false, _wifiFields);
                    SetReadOnly(false, _fourGFields);
                    SetReadOnly(true, _mqttFields);
                    SetReadOnly(true, _satcomFields);
                    break;

                case "TCP/4G":
                    ShowControls(_tcpFields);
                    ShowControls(_wifiFields);
                    ShowControls(_fourGFields);
                    ShowControls(_satcomFields);
                    SetReadOnly(false, _tcpFields);
                    SetReadOnly(true, _wifiFields);
                    SetReadOnly(true, _satcomFields);
                    SetReadOnly(true, _mqttFields);
                    SetReadOnly(false, _fourGFields);
                    break;
            }
        }

        /// <summary>
        /// Returns the top-level row panel that directly sits inside the UserControl,
        /// which wraps the given field. This is the unit we hide/show.
        /// </summary>
        private Control? GetRowPanel(Control field)
        {
            Control? current = field;
            while (current.Parent != null && !(current.Parent is UserControl) && !(current.Parent is Form))
            {
                current = current.Parent;
            }
            return (current == field) ? null : current;
        }

        /// <summary>
        /// Hides only the top-level row panel for each field,
        /// so labels and other siblings inside are hidden together as a unit.
        /// </summary>
        private void HideAllRows()
        {
            foreach (var field in _allFields)
            {
                Control? rowPanel = GetRowPanel(field);
                if (rowPanel != null)
                {
                    rowPanel.Visible = false;
                }
                else
                {
                    field.Visible = false;
                }
            }
        }


        #region Checkbox (Elpis / Ext)
        private void CheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            _isLoading = true; 

            if (sender == edit_ElpisServer)
            {
                if (edit_ElpisServer.Checked)
                {
                    edit_extServer.Checked = false;

                    config.ElpisServer = "Yes";
                    config.ExtServer = "No";
                }
                else
                {
                    config.ElpisServer = "No";
                }
            }
            else if (sender == edit_extServer)
            {
                if (edit_extServer.Checked)
                {
                    edit_ElpisServer.Checked = false;

                    config.ElpisServer = "No";
                    config.ExtServer = "Yes";
                }
                else
                {
                    config.ExtServer = "No";
                }
            }

            _isLoading = false; 
        }

        /// <summary>
        /// Shows the row panels for the given fields and restores
        /// visibility of all ancestors and siblings (labels, etc.).
        /// </summary>
        private void ShowControls(TextBox[] fields)
        {
            foreach (var field in fields)
            {
                // Make the textbox itself visible
                field.Visible = true;

                // Walk up the parent chain (stopping at UserControl/Form)
                // and make each container visible, also restoring all its children
                Control current = field.Parent;
                while (current != null && !(current is UserControl) && !(current is Form))
                {
                    current.Visible = true;

                    // Restore all siblings (labels, pictureboxes, etc.) in this container
                    foreach (Control child in current.Controls)
                    {
                        child.Visible = true;
                    }

                    current = current.Parent;
                }
            }
        }

        /// <summary>
        /// Shows all rows (used when config is null or protocol is unmatched).
        /// </summary>
        private void ShowAllRows()
        {
            ShowControls(_allFields);
        }

        private void SetReadOnly(bool readOnly, TextBox[] fields)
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

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox textBox) return;
            if (textBox.ReadOnly) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            if (textBox == edit_ServerIP) config.ServerIP = textBox.Text;
            else if (textBox == edit_ServerPort) config.ServerPort = textBox.Text;
            else if (textBox == edit_Username) config.Username = textBox.Text;
            else if (textBox == edit_Password) config.Password = textBox.Text;
            else if (textBox == edit_MQTTServerIP) config.ServerIpUrl = textBox.Text;
            else if (textBox == edit_MQTTPort) config.Port = textBox.Text;
            else if (textBox == edit_TopicName) config.TopicName = textBox.Text;
            else if (textBox == edit_WifiUsername) config.WifiUsername = textBox.Text;
            else if (textBox == edit_WifiPassword) config.WifiPassword = textBox.Text;
            else if (textBox == edit_SatcomPostTime) config.SatcomPostTime = textBox.Text;
            else if (textBox == edit_SatcomMinSigStr) config.SatcomMinStr = textBox.Text;
            else if (textBox == edit_FourGPost) config.FourGPost = textBox.Text;
            else if (textBox == edit_FourGMinStr) config.FourGMinStr = textBox.Text;
            else if (textBox == edit_SetOffSetValue) config.SetOffSetValue = textBox.Text;
        }
    }
    #endregion
}