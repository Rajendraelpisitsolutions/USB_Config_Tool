using Device_Config_Tool.Models;
using Device_Config_Tool.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    public partial class ADC : UserControl
    {
        public ADC()
        {
            InitializeComponent();
            InitializeProtocolSelection();
            cmd_RmsWindow.SelectedIndexChanged += CmbProtocol_SelectedIndexChanged;
        }

        private void InitializeProtocolSelection()
        {
            cmd_RmsWindow.DataSource = null;
            cmd_RmsWindow.Items.Clear();
            cmd_RmsWindow.Items.AddRange(new object[]
            {
                "RMS",
                "Window"
            });
            cmd_RmsWindow.IntegralHeight = false;
            cmd_RmsWindow.DropDownHeight = 90;
            cmd_RmsWindow.Sorted = false;
            cmd_RmsWindow.SelectedIndex = 0;
        }

        private void Adc_Load(object sender, EventArgs e)
        {
            AdcInfo();
        }

        public void AdcInfo()
        {
            // Reached from the device thread via condition(); a page disposed on sign-out
            // must not be written to.
            if (IsDisposed || Disposing)
            {
                return;
            }

            SignalConfigurationModel vasConfig = USB_communication.signalConfiguration;

            if (!string.IsNullOrEmpty(vasConfig.RmsCalculation))
            {
                if (vasConfig.RmsCalculation == "1")
                {
                    cmd_RmsWindow.SelectedIndex = 0; 
                }
                else if (vasConfig.RmsCalculation == "2")
                {
                    cmd_RmsWindow.SelectedIndex = 1;
                }
            }

            // Load all ADC field values
            SetControlText(txtSignal0, vasConfig.SignalZero);
            SetControlText(txtSignal1, vasConfig.SignalOne);
            SetControlText(txtSignal2, vasConfig.SignalTwo);
            SetControlText(txtSignal3, vasConfig.SignalThree);
            SetControlText(txtGain0, vasConfig.GainZero);
            SetControlText(txtGain1, vasConfig.GainOne);
            SetControlText(txtGain2, vasConfig.GainTwo);
            SetControlText(txtGain3, vasConfig.GainThree);
            SetControlText(txtGainMax, vasConfig.GainMax);
            SetControlText(txtGainMin, vasConfig.GainMin);
            SetControlText(txtOffset0, vasConfig.OffsetZero);
            SetControlText(txtOffset1, vasConfig.OffsetOne);
            SetControlText(txtOffset2, vasConfig.OffsetTwo);
            SetControlText(txtOffset3, vasConfig.OffsetThree);
            SetControlText(txtVoltageMax, vasConfig.VoltageMax);
            SetControlText(txtVoltageMin, vasConfig.VoltageMin);
        }


        private void CmbProtocol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Map selection to value: TCP = "1", UDP = "2"
            if (cmd_RmsWindow.SelectedIndex == 0)
            {
                USB_communication.signalConfiguration.RmsCalculation = "1";
            }
            else if (cmd_RmsWindow.SelectedIndex == 1)
            {
                USB_communication.signalConfiguration.RmsCalculation = "2";
            }
            UpdateUIForProtocol(USB_communication.signalConfiguration.RmsCalculation);
        }

        private void UpdateUIForProtocol(string? protocol)
        {
            switch (protocol)
            {
                case "1":
                    //ShowTCP();
                    break;
                case "2":
                    //ShowUDP();
                    break;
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
                control.BeginInvoke(new Action(() => control.Text = text ?? string.Empty));
            }
            else
            {
                control.Text = text ?? string.Empty;
            }
        }


        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (sender is not TextBox textBox)
            {
                return;
            }
            // Update configuration based on which textbox changed
            if (textBox == txtSignal0)
            {
                USB_communication.signalConfiguration.SignalZero = textBox.Text;
            }
            else if (textBox == txtSignal1)
            {
                USB_communication.signalConfiguration.SignalOne = textBox.Text;
            }
            else if (textBox == txtSignal2)
            {
                USB_communication.signalConfiguration.SignalTwo = textBox.Text;
            }
            else if (textBox == txtSignal3)
            {
                USB_communication.signalConfiguration.SignalThree = textBox.Text;
            }
            else if (textBox == txtOffset0)
            {
                USB_communication.signalConfiguration.OffsetZero = textBox.Text;
            }
            else if (textBox == txtOffset1)
            {
                USB_communication.signalConfiguration.OffsetOne = textBox.Text;
            }
            else if (textBox == txtOffset2)
            {
                USB_communication.signalConfiguration.OffsetTwo = textBox.Text;
            }
            else if (textBox == txtOffset3)
            {
                USB_communication.signalConfiguration.OffsetThree = textBox.Text;
            }
            else if (textBox == txtVoltageMax)
            {
                USB_communication.signalConfiguration.VoltageMax = textBox.Text;
            }
            else if (textBox == txtVoltageMin)
            {
                USB_communication.signalConfiguration.VoltageMin = textBox.Text;
            }
            else if (textBox == txtGainMax)
            {
                USB_communication.signalConfiguration.GainMax = textBox.Text;
            }
            else if (textBox == txtGainMin)
            {
                USB_communication.signalConfiguration.GainMin = textBox.Text;
            }
            else if (textBox == txtGain0)
            {
                USB_communication.signalConfiguration.GainZero = textBox.Text;
            }
            else if (textBox == txtGain1)
            {
                USB_communication.signalConfiguration.GainOne = textBox.Text;
            }
            else if (textBox == txtGain2)
            {
                USB_communication.signalConfiguration.GainTwo = textBox.Text;
            }
            else if (textBox == txtGain3)
            {
                USB_communication.signalConfiguration.GainThree = textBox.Text;
            }
        }
    }
}