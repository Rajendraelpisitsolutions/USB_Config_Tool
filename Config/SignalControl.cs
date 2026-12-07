using Device_Config_Tool.Service;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    public partial class SignalControl : UserControl
    {
        private bool _isLoading = false;

        private TextBox[] _signalFields;
        private Label[] _signalLabels;

        public SignalControl()
        {
            InitializeComponent();
            InitializeFields();
            LoadDropdown();
        }

        [MemberNotNull(nameof(_signalFields), nameof(_signalLabels))]
        private void InitializeFields()
        {
            _signalFields = new TextBox[]
            {
            edit_Signal1, edit_Signal2, edit_Signal3, edit_Signal4, edit_Signal5,
            edit_Signal6, edit_Signal7, edit_Signal8, edit_Signal9, edit_Signal10
            };

            _signalLabels = new Label[]
            {
            Lbl_Signal1, Lbl_Signal2, Lbl_Signal3, Lbl_Signal4, Lbl_Signal5,
            Lbl_Signal6, Lbl_Signal7, Lbl_Signal8, Lbl_Signal9, Lbl_Signal10
            };

            foreach (var field in _signalFields)
            {
                field.TextChanged += TextBox_TextChanged;
            }
        }

        private void LoadDropdown()
        {
            edit_SignalCount.Items.Clear();

            for (int i = 1; i <= 10; i++)
            {
                edit_SignalCount.Items.Add(i.ToString());
            }

            edit_SignalCount.SelectedIndex = 0;
        }

        private void SignalControl_Load(object sender, EventArgs e)
        {
            SignalInfo();
        }

        public void SignalInfo()
        {
            try
            {
                if (IsDisposed || Disposing)
                {
                    return;
                }

                // The device reports Connected from a WMI / serial thread, so this can arrive off
                // the UI thread. InvokeRequired cannot be trusted on its own: it answers false on a
                // control that has no handle yet, which let this whole method run on the background
                // thread and create the handle there. When that thread ended the handle died with
                // it, and the next access threw "Cannot access a disposed object".
                if (!IsHandleCreated)
                {
                    // Nothing on screen to update. SignalControl_Load calls this again once the
                    // page is first shown, which is where the values actually land.
                    return;
                }

                if (InvokeRequired)
                {
                    BeginInvoke(new Action(SignalInfo));
                    return;
                }

                _isLoading = true;

                var config = USB_communication.signalConfiguration;

                if (config == null)
                {
                    ClearAllFields();
                    UpdateSignalEditState(0);
                    return;
                }

                string?[] values =
                {
                    config.SignalList1, config.SignalList2, config.SignalList3,
                    config.SignalList4, config.SignalList5, config.SignalList6,
                    config.SignalList7, config.SignalList8, config.SignalList9,
                    config.SignalList10
                };

                for (int i = 0; i < _signalFields.Length; i++)
                {
                    if (IsAlive(_signalFields[i]))
                    {
                        _signalFields[i].Text = values[i] ?? "";
                    }
                }

                int count = int.TryParse(config.SignalLists, out int c) ? c : 0;

                SetComboBoxValue(edit_SignalCount, count.ToString());

                UpdateSignalEditState(count);
                ApplyDevicePermissions();
            }
            finally
            {
                _isLoading = false;
            }
        }

        /// <summary>
        /// A control is safe to touch only while it still exists. A BeginInvoke queued before the
        /// page was torn down can run afterwards, and the pages are disposed together with the main
        /// window on sign-out.
        /// </summary>
        private static bool IsAlive(Control? control) =>
            control != null && !control.IsDisposed && !control.Disposing;

        private void UpdateSignalEditState(int count)
        {
            if (!IsAlive(tableLayoutPanel1))
            {
                return;
            }

            tableLayoutPanel1.SuspendLayout();

            count = Math.Max(0, Math.Min(10, count));

            for (int i = 0; i < _signalFields.Length; i++)
            {
                bool isVisible = i < count;

                if (IsAlive(_signalFields[i]))
                {
                    _signalFields[i].Visible = isVisible;
                    _signalFields[i].ReadOnly = !isVisible;
                    _signalFields[i].BackColor = isVisible ? Color.White : Color.LightGray;
                }

                if (IsAlive(_signalLabels[i]))
                {
                    _signalLabels[i].Visible = isVisible;
                }
            }

            tableLayoutPanel1.ResumeLayout();
        }

        private void ApplyDevicePermissions()
        {
            var config = USB_communication.signalConfiguration;
            if (config == null) return;

            string deviceId = !string.IsNullOrWhiteSpace(config.DevID) ? config.DevID!.Trim().ToUpper()
                : !string.IsNullOrWhiteSpace(config.DeviceID) ? config.DeviceID!.Trim().ToUpper() : string.Empty;

            bool locked = deviceId == "IRD001";

            SetEnabled(!locked, _signalFields);
            if (IsAlive(edit_SignalCount))
            {
                edit_SignalCount.Enabled = !locked;
            }
        }


        private void ComboBox_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            // Nothing selected (the list was just cleared) or not a number: nothing to apply. This
            // used to throw from inside the event handler.
            if (!int.TryParse(edit_SignalCount.SelectedItem?.ToString(), out int count))
            {
                return;
            }

            config.SignalLists = count.ToString();

            UpdateSignalEditState(count);
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;

            if (sender is not TextBox textBox || textBox.ReadOnly)
            {
                return;
            }
            var config = USB_communication.signalConfiguration;
            if (config == null)
            {
                return;
            }
            int index = Array.IndexOf(_signalFields, textBox);
            if (index < 0)
            {
                return;
            }
            switch (index)
            {
                case 0: config.SignalList1 = textBox.Text; break;
                case 1: config.SignalList2 = textBox.Text; break;
                case 2: config.SignalList3 = textBox.Text; break;
                case 3: config.SignalList4 = textBox.Text; break;
                case 4: config.SignalList5 = textBox.Text; break;
                case 5: config.SignalList6 = textBox.Text; break;
                case 6: config.SignalList7 = textBox.Text; break;
                case 7: config.SignalList8 = textBox.Text; break;
                case 8: config.SignalList9 = textBox.Text; break;
                case 9: config.SignalList10 = textBox.Text; break;
            }
        }

        private void ClearAllFields()
        {
            foreach (var field in _signalFields)
            {
                if (IsAlive(field))
                {
                    field.Text = "";
                }
            }
        }

        private void SetEnabled(bool enabled, params TextBox[] fields)
        {
            foreach (var field in fields)
            {
                if (!IsAlive(field))
                {
                    continue;
                }

                field.Enabled = enabled;
                if (!enabled)
                {
                    field.ReadOnly = true;
                    field.BackColor = Color.LightGray;
                }
                else
                {
                    field.ReadOnly = false;
                    field.BackColor = Color.White;
                }
            }
        }

        private void SetComboBoxValue(ComboBox comboBox, string value)
        {
            if (!IsAlive(comboBox))
            {
                return;
            }

            int index = comboBox.FindStringExact(value);

            if (index >= 0)
            {
                comboBox.SelectedIndex = index;
            }
        }
    }
}