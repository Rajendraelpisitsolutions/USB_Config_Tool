using Device_Config_Tool.Models;
using Device_Config_Tool.Service;

namespace Device_Config_Tool
{
    public partial class DeviceConfigControl : UserControl
    {
        public DeviceConfigControl()
        {
            InitializeComponent();
        }

        private void DeviceConfigControl_Load(object sender, EventArgs e)
        {
            DeviceConfig();
        }

        #region Permission Logic

        private void ApplyPermission()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            string deviceId = !string.IsNullOrWhiteSpace(config.DevID) ? config.DevID!.Trim().ToUpper() : !string.IsNullOrWhiteSpace(config.DeviceID)
                             ? config.DeviceID!.Trim().ToUpper()
                             : string.Empty;

            bool ipEditable = true;
            bool portEditable = true;
            bool rtcEditable = true;
            bool gatewayEditable = true;
            bool postingTime = true;

            switch (deviceId)
            {
                case "IRD001":
                    ipEditable = false;
                    portEditable = false;
                    rtcEditable = false;
                    gatewayEditable = false;
                    postingTime = false;
                    break;

                case "ELP_SEL_004":
                    ipEditable = true;
                    portEditable = true;
                    rtcEditable = true;
                    gatewayEditable = true;
                    break;

                case "mDaq2_1":
                    ipEditable = true;
                    portEditable = true;
                    rtcEditable = true;
                    gatewayEditable = false;
                    postingTime = true;
                    break;

                case "ET3300":
                    ipEditable = true;
                    portEditable = true;
                    rtcEditable = true;
                    gatewayEditable = true;
                    postingTime = false;
                    break;

                case "EG6270_2435_001":
                    ipEditable = true;
                    portEditable = true;
                    gatewayEditable = true;
                    rtcEditable = true;
                    postingTime = true;
                    break;

                default:
                    ipEditable = true;
                    portEditable = true;
                    rtcEditable = true;
                    portEditable = true;
                    break;
            }

            SetField(edit_DeviceIP, ipEditable);
            SetField(edit_DevicePort, portEditable);
            SetField(edit_RTCTime, rtcEditable);
            SetField(edit_PostingTime, postingTime);
            SetField(edit_PPR, postingTime);
            SetField(edit_DeviceGateway, gatewayEditable);
        }

        private void SetField(TextBox textBox, bool enabled)
        {
            textBox.Enabled = enabled;
        }

        #endregion

        #region Load Device Info

        public void DeviceConfig()
        {
            var deviceConfig = USB_communication.signalConfiguration;
            if (deviceConfig == null)
            {
                return;
            }
            SetTextSafe(edit_DeviceIP, deviceConfig.DevIP);
            SetTextSafe(edit_DevicePort, deviceConfig.DevPort);
            SetTextSafe(edit_DeviceGateway, deviceConfig.DevGateway);
            SetTextSafe(edit_RTCTime, deviceConfig.RTCTime);
            SetTextSafe(edit_PostingTime, deviceConfig.PostingTime);
            SetTextSafe(edit_PPR, deviceConfig.PPR);
            ApplyPermission();
        }

        private void SetTextSafe(Control control, string? value)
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
                control.BeginInvoke(new Action(() =>
                {
                    control.Text = value ?? string.Empty;
                }));
            }
            else
            {
                control.Text = value ?? string.Empty;
            }
        }

        #endregion

        #region Text Change Sync

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            if (sender is not TextBox textBox) return;

            if (textBox == edit_DeviceIP)
            {
                config.DevIP = textBox.Text;
            }
            else if (textBox == edit_DevicePort)
            {
                config.DevPort = textBox.Text;
            }
            else if (textBox == edit_DeviceGateway)
            {
                config.DevGateway = textBox.Text;
            }
            else if (textBox == edit_RTCTime)
            {
                config.RTCTime = textBox.Text;
            }
            else if (textBox == edit_PostingTime)
            {
                config.PostingTime = textBox.Text;
            }
            else if (textBox == edit_PPR)
            {
                config.PPR = textBox.Text;
            }
        }
        #endregion
    }
}