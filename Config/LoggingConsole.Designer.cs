namespace Device_Config_Tool.Config
{
    partial class LoggingConsole
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblConsole;
        private System.Windows.Forms.TextBox txtConsole;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // The streaming timer is not owned by components, so it has to be stopped here or
                // it keeps ticking against a disposed TextBox.
                StopStreaming();

                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            topPanel = new System.Windows.Forms.Panel();
            lblConsole = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            txtConsole = new System.Windows.Forms.TextBox();

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();

            SuspendLayout();

            // 
            // topPanel
            // 
            topPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            topPanel.Height = 45;

            // 
            // lblConsole
            // 
            lblConsole.AutoSize = true;
            lblConsole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblConsole.Location = new System.Drawing.Point(15, 12);
            lblConsole.Text = "Console Output";

            // 
            // buttonPanel (Right Side Container)
            // 
            buttonPanel.Dock = DockStyle.Right;
            buttonPanel.Width = 190;
            buttonPanel.Padding = new Padding(0, 8, 10, 0);
            buttonPanel.FlowDirection = FlowDirection.LeftToRight;

            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Size = new System.Drawing.Size(80, 28);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += new System.EventHandler(btnClear_Click);

            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Size = new System.Drawing.Size(80, 28);
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += new System.EventHandler(btnSave_Click);

            // Add buttons to right panel
            buttonPanel.Controls.Add(btnClear);
            buttonPanel.Controls.Add(btnSave);

            // Add controls to topPanel
            topPanel.Controls.Add(lblConsole);
            topPanel.Controls.Add(buttonPanel);

            // 
            // txtConsole
            // 
            txtConsole.BackColor = System.Drawing.Color.Black;
            txtConsole.Dock = DockStyle.Fill;
            txtConsole.Font = new System.Drawing.Font("Consolas", 10F);
            txtConsole.ForeColor = System.Drawing.Color.Lime;
            txtConsole.Multiline = true;
            txtConsole.ReadOnly = true;
            txtConsole.ScrollBars = ScrollBars.Both;
            txtConsole.WordWrap = false;

            // 
            // LoggingConsole (UserControl)
            // 
            Controls.Add(txtConsole);
            Controls.Add(topPanel);

            Name = "LoggingConsole";
            Size = new System.Drawing.Size(1200, 450);

            ResumeLayout(false);
            //AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            //Controls.Add(txtConsole);
            //Controls.Add(topPanel);
            //Name = "LoggingConsole";
            //Size = new System.Drawing.Size(1200, 450);

            //topPanel.ResumeLayout(false);
            //topPanel.PerformLayout();
            //ResumeLayout(false);
            //PerformLayout();
        }
    }
}