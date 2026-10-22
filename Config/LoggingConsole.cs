using System;
using System.Windows.Forms;
using Device_Config_Tool.Service;

namespace Device_Config_Tool.Config
{
    public partial class LoggingConsole : UserControl
    {
        // Method to handle continuous streaming data
        // Add this field to LoggingConsole
        private System.Windows.Forms.Timer? _streamingTimer;

        public void AppendStreamingData(Func<string?> dataProvider, int intervalMs = 200)
        {
            if (_streamingTimer != null)
            {
                _streamingTimer.Stop();
                _streamingTimer.Dispose();
            }
            _streamingTimer = new System.Windows.Forms.Timer();
            _streamingTimer.Interval = intervalMs;
            _streamingTimer.Tick += (s, e) =>
            {
                string? data = dataProvider();
                if (!string.IsNullOrWhiteSpace(data))
                {
                    AppendToConsole(data);
                }
            };
            _streamingTimer.Start();
        }
        public LoggingConsole()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Stops the log stream. The timer is created with new Timer() rather than added to
        /// components, so the designer's Dispose never touched it: after the console was disposed
        /// the timer kept ticking, and the next AppendToConsole called Invoke on a dead TextBox —
        /// "Cannot access a disposed object. Object name: 'TextBox'".
        /// </summary>
        public void StopStreaming()
        {
            if (_streamingTimer == null)
            {
                return;
            }

            _streamingTimer.Stop();
            _streamingTimer.Dispose();
            _streamingTimer = null;
        }

        public void AppendToConsole(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            // Invoke throws on a disposed control, unlike setting Text, so the state has to be
            // checked before marshalling as well as after arriving.
            if (IsDisposed || Disposing || txtConsole.IsDisposed || txtConsole.Disposing
                || !txtConsole.IsHandleCreated)
            {
                return;
            }

            // Marshal back to UI thread if called from background thread
            if (txtConsole.InvokeRequired)
            {
                txtConsole.Invoke(new Action<string>(AppendToConsole), text);
                return;
            }

            txtConsole.AppendText(text + Environment.NewLine);

            // AppendText alone is harmless, but these two force handle access.
            txtConsole.SelectionStart = txtConsole.Text.Length;
            txtConsole.ScrollToCaret();
        }

        public void ClearConsole()
        {
            if (IsDisposed || Disposing || txtConsole.IsDisposed || txtConsole.Disposing
                || !txtConsole.IsHandleCreated)
            {
                return;
            }

            if (txtConsole.InvokeRequired)
            {
                txtConsole.Invoke(new Action(ClearConsole));
                return;
            }

            txtConsole.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Nothing to save if console is empty
            if (string.IsNullOrWhiteSpace(txtConsole.Text))
            {
                USBUtility.Show("Console is empty. Nothing to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Text Files (*.txt)|*.txt|Log Files (*.log)|*.log|All Files (*.*)|*.*";
                    saveFileDialog.DefaultExt = "txt";
                    saveFileDialog.FileName = $"ConsoleLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        System.IO.File.WriteAllText(saveFileDialog.FileName, txtConsole.Text);

                        USBUtility.Show("Console log saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                USBUtility.ShowError($"Error saving file: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Nothing to clear if already empty
            if (string.IsNullOrWhiteSpace(txtConsole.Text))
            {
                return;
            }

            if (USBUtility.Show("Are you sure you want to clear the console?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ClearConsole();
            }
        }
    }
}