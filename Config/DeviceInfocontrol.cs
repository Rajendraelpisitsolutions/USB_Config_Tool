﻿using Device_Config_Tool.Login;
using Device_Config_Tool.Models;
using Device_Config_Tool.Service;

namespace Device_Config_Tool.Config
{
    public partial class DeviceInfocontrol : UserControl
    {
        public DeviceInfocontrol()
        {
            InitializeComponent();
            InitializeDropdowns();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Unsubscribe to prevent callbacks firing after control disposal.
                try
                {
                    foreach (var textbox in GetAllTextBoxes())
                    {
                        textbox.TextChanged -= TextBox_TextChanged;
                    }
                }
                catch
                {
                    // ignore - disposing may occur during partial initialization/teardown
                }

                // Note: combo/checkbox events are wired in Designer; no code-unsubscribe needed here.

                // The designer's components container; this Dispose replaces the designer's own.
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void DeviceInfocontrol_Load(object sender, EventArgs e)
        {
            if (CurrentUser.Username == "User")
            {
                SetAllFieldsReadOnly();
            }
        }


        #region Permission Logic

        private void ApplyFieldPermissions()
        {
            if (IsDisposed || Disposing) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            if (CurrentUser.Username == "User")
            {
                SetAllFieldsReadOnly();
                return;
            }

            string deviceId = config.DevID ?? config.DeviceID ?? "";

            SetAllFieldsReadOnly();

            switch (deviceId)
            {
                case "mDaq2_1":
                    SetAllFieldsEditable();
                    combo_TestIdType.Enabled = true;
                    chk_Calibration.Enabled = true;
                    chk_ReportToPendrive.Enabled = true;
                    // Software Update is for ET3300 only; every other device leaves it off.
                    combo_SoftwareUpdate.Enabled = false;
                    break;


                case "ET3300":
                    SetAllFieldsEditable();
                    combo_TestIdType.Enabled = false;
                    chk_Calibration.Enabled = false;
                    chk_ReportToPendrive.Enabled = false;
                    // The only device that offers Software Update.
                    combo_SoftwareUpdate.Enabled = true;
                    break;


                case "ELP_SEL_004":
                    SetAllFieldsEditable();
                    edit_TestId.ReadOnly = true;
                    combo_TestIdType.Enabled = true;
                    chk_Calibration.Enabled = true;
                    chk_ReportToPendrive.Enabled = true;
                    // Software Update is for ET3300 only; every other device leaves it off.
                    combo_SoftwareUpdate.Enabled = false;
                    break;

                case "IRD001":
                    SetAllFieldsReadOnly();
                    break;

                case "EG6270_2435_001":
                    SetAllFieldsEditable();
                    edit_TestId.ReadOnly = false;
                    combo_TestIdType.Enabled = false;
                    chk_Calibration.Enabled = false;
                    chk_ReportToPendrive.Enabled = false;
                    combo_SoftwareUpdate.Enabled = false;
                    break;

                case "IR010": 
                    SetField(edit_TestId, false);
                    break;
            }

            ApplyTestIdMode(config.TestIdType);
        }

        private void SetField(TextBox textBox, bool readOnly)
        {
            textBox.ReadOnly = readOnly;
            textBox.BackColor = readOnly
                ? SystemColors.Control
                : SystemColors.Window;
        }

        private void SetAllFieldsReadOnly()
        {
            foreach (var textbox in GetAllTextBoxes())
            {
                if (textbox == null || textbox.IsDisposed || textbox.Disposing) continue;
                SetField(textbox, true);
            }

            if (combo_TestIdType != null && !combo_TestIdType.IsDisposed && !combo_TestIdType.Disposing)
                combo_TestIdType.Enabled = false;
            if (chk_Calibration != null && !chk_Calibration.IsDisposed && !chk_Calibration.Disposing)
                chk_Calibration.Enabled = false;
            if (chk_ReportToPendrive != null && !chk_ReportToPendrive.IsDisposed && !chk_ReportToPendrive.Disposing)
                chk_ReportToPendrive.Enabled = false;
            if (combo_SoftwareUpdate != null && !combo_SoftwareUpdate.IsDisposed && !combo_SoftwareUpdate.Disposing)
                combo_SoftwareUpdate.Enabled = false;
        }


        private void SetAllFieldsEditable()
        {
            foreach (var textbox in GetAllTextBoxe())
            {
                if (textbox == null || textbox.IsDisposed || textbox.Disposing) continue;
                SetField(textbox, false);
            }
        }

        private TextBox[] GetAllTextBoxe()
        {
            return new[]
            {
                edit_DeviceId,
                edit_DeviceName,
                edit_SerialNo,
                edit_SoftwareVersion,
                edit_HardwareVersion,
                edit_FlashDate,

            };
        }

        private TextBox[] GetAllTextBoxes()
        {
            return new[]
            {
                edit_DeviceId,
                edit_DeviceName,
                edit_SerialNo,
                edit_SoftwareVersion,
                edit_HardwareVersion,
                edit_FlashDate,
                edit_CustomerName,
                edit_DevicePartNo,
                edit_TestId,
                edit_SenserModel,
                edit_CalibrationDate
            };
        }

        #endregion

        #region Load Device Info

        /// <summary>
        /// The Software Update option the operator has chosen (Disable, Latest or Old), read
        /// straight from the dropdown. The packet sends its number (0, 1 or 2), not the word. The packet uses this rather than the model because
        /// ProcessDeviceInfo replaces the model on every device poll, which would otherwise
        /// discard the operator's choice between picking it and pressing Update.
        /// </summary>
        public string SoftwareUpdateOption =>
            combo_SoftwareUpdate != null && !combo_SoftwareUpdate.IsDisposed
                ? SignalConfigurationModel.NormalizeSoftwareUpdate(combo_SoftwareUpdate.SelectedItem as string)
                : SignalConfigurationModel.SoftwareUpdateDisabled;

        public void DeviceInfo()
        {
            if (IsDisposed || Disposing) return;

            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            SetControlText(edit_DeviceId, config.DevID);
            SetControlText(edit_DeviceName, config.DevName);
            SetControlText(edit_SerialNo, config.SerialNo);
            SetControlText(edit_SoftwareVersion, config.SwVer);
            SetControlText(edit_HardwareVersion, config.HwVer);
            SetControlText(edit_FlashDate, config.FlashDt.ToString());
            SetControlText(edit_DevicePartNo, config.DevicePartNo);
            SetControlText(edit_CustomerName, config.CustomerName);
            SetControlText(edit_TestId, config.TestId);
            SetControlText(edit_SenserModel, config.SensorModel);
            SetControlText(edit_CalibrationDate, config.CalibrationDate);

            SetComboBoxValue(combo_TestIdType, config.TestIdType);
            SetControlChecked(chk_Calibration, config.Calibration);
            SetControlChecked(chk_ReportToPendrive, config.ReportToPendrive);
            // Shows what the device reports. The parser has already turned 0 / 1 / 2 into
            // Disable / Latest / Old, and anything else into Disable, so the dropdown always
            // lands on a real option.
            SetComboBoxValue(combo_SoftwareUpdate, config.SoftwareUpdate);

            ApplyFieldPermissions();
        }

        #endregion

        #region Helpers

        private void SetControlText(Control control, string? text)
        {
            if (control == null) return;
            if (control.IsDisposed || control.Disposing) return;
            // Deliberately no IsHandleCreated check. This page is built in the ConfigTab
            // constructor and only parented when its tab is clicked, so at connect time it
            // has no handle - and requiring one made this the single call that could never
            // run, leaving the control showing one thing while the model held another.
            // Unlike Invoke or Visible, assigning Text/Checked/SelectedItem without a handle
            // is safe: the value is stored and applied when the handle is created.

            if (control.InvokeRequired)
            {
                control.BeginInvoke(new Action(() =>
                {
                    if (control.IsDisposed || control.Disposing) return;
                    control.Text = text ?? "";
                }));
            }
            else
            {
                control.Text = text ?? "";
            }
        }

        private void SetComboBoxValue(ComboBox comboBox, string? value)
        {
            if (string.IsNullOrEmpty(value)) return;

            int index = comboBox.FindStringExact(value);
            if (index >= 0)
            {
                comboBox.SelectedIndex = index;
            }
        }

        private void SetControlChecked(CheckBox checkbox, bool value)
        {
            if (checkbox == null) return;
            if (checkbox.IsDisposed || checkbox.Disposing) return;
            // Deliberately no IsHandleCreated check. This page is built in the ConfigTab
            // constructor and only parented when its tab is clicked, so at connect time it
            // has no handle - and requiring one made this the single call that could never
            // run, leaving the control showing one thing while the model held another.
            // Unlike Invoke or Visible, assigning Text/Checked/SelectedItem without a handle
            // is safe: the value is stored and applied when the handle is created.

            if (checkbox.InvokeRequired)
            {
                checkbox.BeginInvoke(new Action(() =>
                {
                    if (checkbox.IsDisposed || checkbox.Disposing) return;
                    checkbox.Checked = value;
                }));
            }
            else
            {
                checkbox.Checked = value;
            }
        }

        #endregion

        #region Dropdown Setup

        private void InitializeDropdowns()
        {
            combo_TestIdType.Items.Clear();
            combo_TestIdType.Items.AddRange(new[] { "Manual", "Automatic" });
            combo_TestIdType.DropDownStyle = ComboBoxStyle.DropDownList;

            combo_SoftwareUpdate.Items.Clear();
            combo_SoftwareUpdate.Items.AddRange(SignalConfigurationModel.SoftwareUpdateOptions);
            combo_SoftwareUpdate.DropDownStyle = ComboBoxStyle.DropDownList;
            // Never blank: until a device says otherwise, no update is requested.
            combo_SoftwareUpdate.SelectedItem = SignalConfigurationModel.SoftwareUpdateDisabled;
        }

        #endregion

        #region TestId Logic

        private void ApplyTestIdMode(string? testIdTypeValue)
        {
            var config = USB_communication.signalConfiguration;
            if (config == null || string.IsNullOrEmpty(testIdTypeValue))
            {
                return;
            }
            bool isManual = testIdTypeValue == "Manual";
            SetField(edit_TestId, !isManual);
        }

        private void ComboBox_SelectionChanged(object sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null || sender is not ComboBox comboBox)
            {
                return;
            }
            string selectedValue = comboBox.SelectedItem?.ToString() ?? "";
            USB_communication.signalConfiguration.TestIdType = selectedValue;

            ApplyTestIdMode(selectedValue);
        }

        #endregion

        #region CheckBox Events

        private void ChkReportToPendrive_CheckedChanged(object sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null) return;
            USB_communication.signalConfiguration.ReportToPendrive = chk_ReportToPendrive.Checked;
        }

        private void CalibrationChkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null) return;
            USB_communication.signalConfiguration.Calibration = chk_Calibration.Checked;
        }

        #endregion

        #region Software Update

        private void ComboSoftwareUpdate_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null) return;
            USB_communication.signalConfiguration.SoftwareUpdate = SoftwareUpdateOption;
        }

        #endregion

        #region TextBox Events

        //private void WireTextBoxEvents()
        //{
        //    foreach (var textbox in GetAllTextBoxes())
        //    {
        //        textbox.TextChanged += TextBox_TextChanged;
        //    }
        //}

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null) return;
            if (sender is not TextBox textBox) return;

            var config = USB_communication.signalConfiguration;

            if (textBox == edit_DeviceName)
                config.DevName = textBox.Text;
            else if (textBox == edit_DeviceId)
                config.DevID = textBox.Text;
            else if (textBox == edit_SerialNo)
                config.SerialNo = textBox.Text;
            else if (textBox == edit_SoftwareVersion)
                config.SwVer = textBox.Text;
            else if (textBox == edit_HardwareVersion)
                config.HwVer = textBox.Text;
            else if (textBox == edit_FlashDate && DateOnly.TryParse(textBox.Text, out DateOnly flashDate))
                config.FlashDt = flashDate;
            else if (textBox == edit_CustomerName)
                config.CustomerName = textBox.Text;
            else if (textBox == edit_DevicePartNo)
                config.DevicePartNo = textBox.Text;
            else if (textBox == edit_TestId)
                config.TestId = textBox.Text;
            else if (textBox == edit_SenserModel)
                config.SensorModel = textBox.Text;
            else if (textBox == edit_CalibrationDate)
                config.CalibrationDate = textBox.Text;
        }

        #endregion
    }
}