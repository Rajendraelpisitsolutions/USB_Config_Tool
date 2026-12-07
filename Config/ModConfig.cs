using System;
using System.Windows.Forms;
using Device_Config_Tool.Service;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ComboBox = System.Windows.Forms.ComboBox;
using TextBox = System.Windows.Forms.TextBox;

namespace Device_Config_Tool.Config
{
    public partial class ModConfig : UserControl
    {
        private bool _isLoading = false;

        public ModConfig()
        {
            InitializeComponent();
            InitializeDropdowns();
            AttachEventHandlers();
        }

        private void ModConfig_Load(object sender, EventArgs e)
        {
            LoadConfigToUI();
        }

        #region Load UI

        public void LoadConfigToUI()
        {
            // Reached from the device thread via condition(); a page disposed on sign-out
            // must not be written to.
            if (IsDisposed || Disposing)
            {
                return;
            }

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            _isLoading = true;

            // RS232
            cmb_RS232_Enable.SelectedItem = config.RS232_Enable == "1" ? "Enable" : "Disable";
            txt_RS232_Name.Text = config.RS232_Name;
            txt_RS232_BaudRate.Text = config.RS232_BaudRate;
            txt_RS232_Parity.Text = config.RS232_Parity;
            txt_RS232_DataBit.Text = config.RS232_DataBit;
            txt_RS232_StopBit.Text = config.RS232_StopBit;

            // RS485
            cmb_RS485_Enable.SelectedItem = config.RS485_Enable == "1" ? "Enable" : "Disable";
            cmb_RS485_Name.SelectedItem = config.RS485_Name;
            txt_RS485_BaudRate.Text = config.RS485_BaudRate;
            cmb_RS485_Parity.Text = config.RS485_Parity;
            txt_RS485_DataBit.Text = config.RS485_DataBit;
            txt_RS485_StopBit.Text = config.RS485_StopBit;

            // Email
            txt_Email_User.Text = config.Email_User;
            txt_Email_Password.Text = config.Email_Password;
            txt_Email_Recipient1.Text = config.Email_Recipient1;
            txt_Email_Recipient2.Text = config.Email_Recipient2;
            txt_Email_Recipient3.Text = config.Email_Recipient3;

            _isLoading = false;

            // Re-applied on every device reply, not just when the page first opens: whether the
            // Email boxes can be edited depends on what this reply contained.
            ApplyPermissions();
        }

        #endregion

        #region Permission

        private void ApplyPermissions()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            // ET3300 only - the same device the Update button sends the Email settings to.
            bool isEditable = (config.DevID ?? config.DeviceID) == "ET3300";
            SetFieldsEditable(isEditable);
        }

        private void SetFieldsEditable(bool editable)
        {
            cmb_RS232_Enable.Enabled = editable;
            cmb_RS485_Enable.Enabled = editable;
            cmb_RS485_Name.Enabled = editable;
            cmb_RS485_Parity.Enabled = editable;

            txt_RS232_Name.ReadOnly = !editable;
            txt_RS232_BaudRate.ReadOnly = !editable;
            txt_RS232_Parity.ReadOnly = !editable;
            txt_RS232_DataBit.ReadOnly = !editable;
            txt_RS232_StopBit.ReadOnly = !editable;

            txt_RS485_BaudRate.ReadOnly = !editable;
            txt_RS485_DataBit.ReadOnly = !editable;
            txt_RS485_StopBit.ReadOnly = !editable;

            txt_Email_User.ReadOnly = !editable;
            txt_Email_Password.ReadOnly = !editable;
            txt_Email_Recipient1.ReadOnly = !editable;
            txt_Email_Recipient2.ReadOnly = !editable;
            txt_Email_Recipient3.ReadOnly = !editable;
        }

        #endregion

        #region Dropdown Setup

        private void InitializeDropdowns()
        {
            cmb_RS232_Enable.Items.AddRange(new[] { "Enable", "Disable" });
            cmb_RS485_Enable.Items.AddRange(new[] { "Enable", "Disable" });
            cmb_RS485_Name.Items.AddRange(new[] { "Milk Temp", "Battery Temp" });
            cmb_RS485_Parity.Items.AddRange(new[] { "Even","Odd","None" });

            cmb_RS232_Enable.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_RS485_Enable.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_RS485_Name.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_RS485_Parity.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        #endregion

        #region Events

        private void AttachEventHandlers()
        {
            cmb_RS232_Enable.SelectedIndexChanged += ComboBox_SelectionChanged;
            cmb_RS485_Enable.SelectedIndexChanged += ComboBox_SelectionChanged;
            cmb_RS485_Name.SelectedIndexChanged += RS485_SelectionChanged;

            txt_RS232_Name.TextChanged += Text_TextChanged;
            txt_RS232_BaudRate.TextChanged += Text_TextChanged;
            txt_RS232_Parity.TextChanged += Text_TextChanged;
            txt_RS232_DataBit.TextChanged += Text_TextChanged;
            txt_RS232_StopBit.TextChanged += Text_TextChanged;
            txt_RS485_BaudRate.TextChanged += Text_TextChanged;
            txt_RS485_DataBit.TextChanged += Text_TextChanged;
            txt_RS485_StopBit.TextChanged += Text_TextChanged;
        }

        private void RS485_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;

            var config = USB_communication.signalConfiguration;
            if (config == null || sender is not ComboBox comboBox)
            {
                return;
            }
            string selectedValue = comboBox.SelectedItem?.ToString() ?? string.Empty;
            config.RS485_Name = selectedValue;
        }

        private void ComboBox_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            if (sender == cmb_RS232_Enable)
            {
                config.RS232_Enable = cmb_RS232_Enable.SelectedItem?.ToString() == "Enable" ? "1" : "0";
            }
            else if (sender == cmb_RS485_Enable)
            {
                config.RS485_Enable = cmb_RS485_Enable.SelectedItem?.ToString() == "Enable" ? "1" : "0";
            }
        }

        private void ComboBox_SelectedChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            var config = USB_communication.signalConfiguration;
            if (config == null || sender is not ComboBox comboBox) return;

            string selectedValue = comboBox.SelectedItem?.ToString() ?? string.Empty;

            config.RS485_Parity = selectedValue;
        }

        private void Text_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;

            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            if (sender is not TextBox txt) return;

            if (txt == txt_RS232_Name)
            {
                config.RS232_Name = txt.Text;
            }
            else if (txt == txt_RS232_BaudRate)
            {
                config.RS232_BaudRate = txt.Text;
            }
            else if (txt == txt_RS232_Parity)
            {
                config.RS232_Parity = txt.Text;
            }
            else if (txt == txt_RS232_DataBit)
            {
                config.RS232_DataBit = txt.Text;
            }
            else if (txt == txt_RS232_StopBit)
            {
                config.RS232_StopBit = txt.Text;
            }
            else if (txt == txt_RS485_BaudRate)
            {
                config.RS485_BaudRate = txt.Text;
            }
            else if (txt == txt_RS485_DataBit)
            {
                config.RS485_DataBit = txt.Text;
            }
            else if (txt == txt_RS485_StopBit)
            {
                config.RS485_StopBit = txt.Text;
            }
            else if (txt == txt_Email_User)
            {
                config.Email_User = txt.Text;
            }
            else if (txt == txt_Email_Password)
            {
                config.Email_Password = txt.Text;
            }
            else if (txt == txt_Email_Recipient1)
            {
                config.Email_Recipient1 = txt.Text;
            }
            else if (txt == txt_Email_Recipient2)
            {
                config.Email_Recipient2 = txt.Text;
            }
            else if (txt == txt_Email_Recipient3)
            {
                config.Email_Recipient3 = txt.Text;
            }
        }
        #endregion
    }
}