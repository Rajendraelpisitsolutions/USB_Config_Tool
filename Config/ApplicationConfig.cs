using System.Windows.Forms;
using Device_Config_Tool.Service;
using Device_Config_Tool.Models;

namespace Device_Config_Tool.Config
{
    public partial class ApplicationConfig : UserControl
    {
        private ToolTip toolTip = new ToolTip();

        public ApplicationConfig()
        {
            InitializeComponent();
            InitializeDropdowns();
            InitializeToolTips();
            AttachEventHandlers();
        }

        private void InitializeToolTips()
        {
            toolTip.SetToolTip(edit_CycleCount, "Select test Cycle Count type (e.g., Continuous or 1–5)");
            toolTip.SetToolTip(edit_ScanInterval, "Select the time interval for scanning readings");
            toolTip.SetToolTip(edit_LogOption, "Define how logs should be recorded");
            toolTip.SetToolTip(edit_TestStandard, "Test standard, like Iso, NAS, All");
        }

        #region Load Info

        private void ApplicationConfig_Load(object sender, EventArgs e)
        {
            ApplicationInfo();
        }

        public void ApplicationInfo()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            SetComboBoxValue(edit_CycleCount, config.CycleCount);
            SetComboBoxValue(edit_ScanInterval, config.ScanInterval);
            SetComboBoxValue(edit_LogOption, config.LogOption);
            SetComboBoxValue(edit_TestStandard, config.TestStandard);
            SetControlChecked(edit_ThreadManager, config.MenuDriven);

            ApplyPermissions();
        }

        private void SetControlChecked(CheckBox checkbox, bool value)
        {
            if (checkbox == null || checkbox.IsDisposed || checkbox.Disposing
                || !checkbox.IsHandleCreated)
            {
                return;
            }

            if (checkbox.InvokeRequired)
            {
                checkbox.BeginInvoke(new Action(() => checkbox.Checked = value));
            }
            else
            {
                checkbox.Checked = value;
            }
        }

        private void SetComboBoxValue(ComboBox comboBox, string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }
            int index = comboBox.FindStringExact(value);
            if (index >= 0)
            {
                comboBox.SelectedIndex = index;
            }
            else
            {
                comboBox.Items.Add(value);
                comboBox.SelectedItem = value;
            }
        }

        #endregion

        #region Permission Logic

        private void ApplyPermissions()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }

            SetFieldsEditable(config.DevID);
        }

        private void SetFieldsEditable(string? deviceId)
        {
            switch (deviceId)
            {
                case "mDaq2_1":
                    edit_CycleCount.Enabled = true;
                    edit_ScanInterval.Enabled = true;
                    edit_LogOption.Enabled = true;
                    edit_TestStandard.Enabled = true;
                    edit_ThreadManager.Enabled = true;
                    break;

                case "ET3300":
                    edit_CycleCount.Enabled = false;
                    edit_ScanInterval.Enabled = false;
                    edit_LogOption.Enabled = false;
                    edit_TestStandard.Enabled = false;
                    edit_ThreadManager.Enabled = true;
                    break;

                default:
                    // Disable all
                    edit_CycleCount.Enabled = false;
                    edit_ScanInterval.Enabled = false;
                    edit_LogOption.Enabled = false;
                    edit_TestStandard.Enabled = false;
                    edit_ThreadManager.Enabled = false;
                    break;
            }
        }

        #endregion

        #region Dropdown Setup

        private void InitializeDropdowns()
        {
            SetupDropdown(edit_CycleCount, new[] { "1", "2", "3", "4", "5", "Continuous" });
            SetupDropdown(edit_ScanInterval, new[] { "1 Minute", "2 Minutes", "3 Minutes", "4 Minutes", "5 Minutes" });
            SetupDropdown(edit_LogOption, new[] { "Every Measure", "Log on changed value", "Log on limit value", "No Logging" });
            SetupDropdown(edit_TestStandard, new[] { "NAS", "ISO", "All" });
        }

        private void SetupDropdown(ComboBox comboBox, string[] items, int defaultIndex = 0)
        {
            comboBox.Items.Clear();
            comboBox.Items.AddRange(items);
            comboBox.SelectedIndex = items.Length > defaultIndex ? defaultIndex : 0;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        #endregion

        #region Event Handlers

        private void AttachEventHandlers()
        {
            edit_CycleCount.SelectedIndexChanged += ComboBox_SelectionChanged;
            edit_ScanInterval.SelectedIndexChanged += ComboBox_SelectionChanged;
            edit_LogOption.SelectedIndexChanged += ComboBox_SelectionChanged;
            edit_TestStandard.SelectedIndexChanged += ComboBox_SelectionChanged;
            edit_ThreadManager.CheckedChanged += ChkMenu_CheckedChanged;
        }

        private void ChkMenu_CheckedChanged(object? sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null)
            {
                return;
            }
            USB_communication.signalConfiguration.MenuDriven = edit_ThreadManager.Checked;
        }

        private void ComboBox_SelectionChanged(object? sender, EventArgs e)
        {
            if (USB_communication.signalConfiguration == null || sender is not ComboBox comboBox)
            {
                return;
            }
            string selectedValue = comboBox.SelectedItem?.ToString() ?? string.Empty;
            var config = USB_communication.signalConfiguration;

            if (comboBox == edit_CycleCount)
            {
                config.CycleCount = selectedValue;
                CycleCount_Label.Text = $"Selected: {selectedValue}";
            }
            else if (comboBox == edit_ScanInterval)
            {
                config.ScanInterval = selectedValue;
                ScanInterval_Label.Text = $"Selected: {selectedValue}";
            }
            else if (comboBox == edit_LogOption)
            {
                config.LogOption = selectedValue;
                LogOption_label.Text = $"Selected: {selectedValue}";
            }
            else if (comboBox == edit_TestStandard)
            {
                config.TestStandard = selectedValue;
                TestStandard_label.Text = $"Selected: {selectedValue}";
            }
        }

        #endregion
    }
}