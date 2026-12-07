using Device_Config_Tool.Models;
using Device_Config_Tool.Service;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    public partial class VasConfig : UserControl
    {
        private TextBox[] _allFields;

        public VasConfig()
        {
            InitializeComponent();
            InitializeProtocolSelection();
            InitializeFields();

            cmb_Protocol.SelectedIndexChanged += CmbProtocol_SelectedIndexChanged;
        }

        [MemberNotNull(nameof(_allFields))]
        private void InitializeFields()
        {
            _allFields = new TextBox[]
            {
                txt_DeviceName,
                txt_DeviceID,
                txt_LocalIP,
                txt_RemoteIP,
                txt_RemotePort,
                txt_LocalGateway,
                txt_LocalNetmask,
                txt_Frequency,
                txt_IntervalMSec,
                txt_DurationMSec,
                txt_AcqCount,
                txt_AcqTrigger,
                txt_Channels
            };
        }

        private void InitializeProtocolSelection()
        {
            cmb_Protocol.DataSource = null;
            cmb_Protocol.Items.Clear();
            cmb_Protocol.Items.AddRange(new object[] { "TCP", "UDP" });
            cmb_Protocol.IntegralHeight = false;
            cmb_Protocol.DropDownHeight = 90;
            cmb_Protocol.Sorted = false;

            if (cmb_Protocol.Items.Count > 0)
            {
                cmb_Protocol.SelectedIndex = 0;
            }
        }

        public void VasConfig_Load(object sender, EventArgs e)
        {
            VasInfo();
        }

        public void VasInfo()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            // InvokeRequired answers false on a control with no handle, so without this the whole
            // method could run on the device thread and create the handle there. VasConfig_Load
            // calls this again once the page is first shown.
            if (!IsHandleCreated)
            {
                return;
            }

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(VasInfo));
                return;
            }

            var vasConfig = USB_communication.signalConfiguration;

            if (vasConfig == null)
            {
                ClearAllFields();
                SetReadOnly(true);
                return;
            }

            cmb_Protocol.SelectedIndexChanged -= CmbProtocol_SelectedIndexChanged;

            if (vasConfig.VasProtocol == "1")
            {
                cmb_Protocol.SelectedItem = "TCP";
            }
            else if (vasConfig.VasProtocol == "2")
            {
                cmb_Protocol.SelectedItem = "UDP";
            }
            cmb_Protocol.SelectedIndexChanged += CmbProtocol_SelectedIndexChanged;

            SetControlText(txt_DeviceName, vasConfig.DeviceName);
            SetControlText(txt_DeviceID, vasConfig.DeviceID);
            SetControlText(txt_LocalIP, vasConfig.LocalIP);
            SetControlText(txt_RemoteIP, vasConfig.RemoteIP);
            SetControlText(txt_RemotePort, vasConfig.RemotePort);
            SetControlText(txt_LocalGateway, vasConfig.LocalGateway);
            SetControlText(txt_LocalNetmask, vasConfig.LocalNetmask);
            SetControlText(txt_Frequency, vasConfig.Frequency);
            SetControlText(txt_IntervalMSec, vasConfig.IntervalMSec);
            SetControlText(txt_DurationMSec, vasConfig.DurationMSec);
            SetControlText(txt_Channels, vasConfig.Channels);
            SetControlText(txt_AcqTrigger, vasConfig.AcqusitionTrigger);
            SetControlText(txt_AcqCount, vasConfig.AcqusitionCant);

            ApplyDevicePermission(vasConfig.DeviceID);
        }

        private void ClearAllFields()
        {
            foreach (var field in _allFields)
            {
                field.Text = "";
            }
        }

        private void ApplyDevicePermission(string? deviceId)
        {
            bool isEditable = string.Equals(deviceId, "IRD001", StringComparison.OrdinalIgnoreCase);
            SetReadOnly(!isEditable);
        }

        private void SetReadOnly(bool readOnly)
        {
            foreach (var field in _allFields)
            {
                field.ReadOnly = readOnly;
                field.BackColor = readOnly ? Color.LightGray : Color.White;
            }
        }

        private void CmbProtocol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmb_Protocol.SelectedIndex < 0)
            {
                return;
            }
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            string selectedProtocol = cmb_Protocol.SelectedItem?.ToString() ?? "";

            if (selectedProtocol == "TCP")
            {
                config.VasProtocol = "1";
            }
            else if (selectedProtocol == "UDP")
            {
                config.VasProtocol = "2";
            }
        }

        private void SetControlText(Control control, string? text)
        {
            if (control == null || control.IsDisposed || control.Disposing
                || !control.IsHandleCreated)
            {
                // No window yet, or already torn down: a queued BeginInvoke that lands
                // after disposal throws "Cannot access a disposed object".
                return;
            }

            if (control.InvokeRequired)
            {
                control.BeginInvoke(new Action(() => control.Text = text ?? ""));
            }
            else
            {
                control.Text = text ?? "";
            }
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox textBox || textBox.ReadOnly)
            {
                return;
            }
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            else if (textBox == txt_DeviceName)
            {
                config.DeviceName = textBox.Text;
            }
            else if (textBox == txt_DeviceID)
            {
                config.DeviceID = textBox.Text;

                ApplyDevicePermission(config.DeviceID);
            }

            else if (textBox == txt_LocalIP) config.LocalIP = textBox.Text;
            else if (textBox == txt_RemoteIP) config.RemoteIP = textBox.Text;
            else if (textBox == txt_RemotePort) config.RemotePort = textBox.Text;
            else if (textBox == txt_LocalGateway) config.LocalGateway = textBox.Text;
            else if (textBox == txt_LocalNetmask) config.LocalNetmask = textBox.Text;
            else if (textBox == txt_Frequency) config.Frequency = textBox.Text;
            else if (textBox == txt_IntervalMSec) config.IntervalMSec = textBox.Text;
            else if (textBox == txt_DurationMSec) config.DurationMSec = textBox.Text;
            else if (textBox == txt_Channels) config.Channels = textBox.Text;
            else if (textBox == txt_AcqCount) config.AcqusitionCant = textBox.Text;
            else if (textBox == txt_AcqTrigger) config.AcqusitionTrigger = textBox.Text;
        }
    }
}