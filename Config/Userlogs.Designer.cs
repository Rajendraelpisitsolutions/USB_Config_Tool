namespace Device_Config_Tool.Config
{
    partial class Userlogs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            Lbl_UserLog = new Label();
            label1 = new Label();
            link_UserLog = new LinkLabel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Linen;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 92F));
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(Lbl_UserLog, 1, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(link_UserLog, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(6, 2, 0, 6);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel1.Size = new Size(80, 50);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 24);
            label2.Name = "label2";
            label2.Size = new Size(1, 15);
            label2.TabIndex = 2;
            label2.Text = "label2";
            // 
            // Lbl_UserLog
            // 
            Lbl_UserLog.AutoSize = true;
            Lbl_UserLog.Dock = DockStyle.Fill;
            Lbl_UserLog.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_UserLog.ImageAlign = ContentAlignment.MiddleLeft;
            Lbl_UserLog.Location = new Point(12, 6);
            Lbl_UserLog.Margin = new Padding(6, 6, 6, 3);
            Lbl_UserLog.Name = "Lbl_UserLog";
            Lbl_UserLog.Size = new Size(62, 15);
            Lbl_UserLog.TabIndex = 0;
            Lbl_UserLog.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(1, 15);
            label1.TabIndex = 4;
            label1.Text = "label1";
            // 
            // link_UserLog
            // 
            link_UserLog.AutoSize = true;
            link_UserLog.Dock = DockStyle.Fill;
            link_UserLog.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            link_UserLog.ImageAlign = ContentAlignment.MiddleLeft;
            link_UserLog.Location = new Point(12, 24);
            link_UserLog.Margin = new Padding(6, 0, 0, 6);
            link_UserLog.Name = "link_UserLog";
            link_UserLog.Size = new Size(68, 20);
            link_UserLog.TabIndex = 3;
            link_UserLog.TabStop = true;
            link_UserLog.Text = "Logout";
            link_UserLog.LinkClicked += link_UserLog_LinkClicked;
            // 
            // Userlogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(80, 50);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Userlogs";
            Text = "Form1";
            Load += Userlogs_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label2;
        private Label Lbl_UserLog;
        private LinkLabel link_UserLog;
        private Label label1;
    }
}