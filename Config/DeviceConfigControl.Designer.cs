using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool
{
    partial class DeviceConfigControl
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            Lbl_DeviceConfigHeader = new Label();
            Lbl_DeviceIP = new Label();
            edit_DeviceIP = new TextBox();
            Lbl_DevicePort = new Label();
            edit_DevicePort = new TextBox();
            Lbl_DeviceGateway = new Label();
            edit_DeviceGateway = new TextBox();
            Lbl_RTCTime = new Label();
            edit_RTCTime = new TextBox();
            Lbl_PostingTime = new Label();
            edit_PostingTime = new TextBox();
            Lbl_PPR = new Label();
            edit_PPR = new TextBox();
            DeviceIP_Label = new Label();
            DevicePort_Label = new Label();
            DeviceGateway_label = new Label();
            RTCTime_Label = new Label();
            PostingTime_Label = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.Controls.Add(Lbl_DeviceConfigHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_DeviceIP, 0, 1);
            tableLayoutPanel1.Controls.Add(edit_DeviceIP, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_DevicePort, 3, 1);
            tableLayoutPanel1.Controls.Add(edit_DevicePort, 4, 1);
            tableLayoutPanel1.Controls.Add(Lbl_DeviceGateway, 0, 2);
            tableLayoutPanel1.Controls.Add(edit_DeviceGateway, 1, 2);
            tableLayoutPanel1.Controls.Add(Lbl_RTCTime, 3, 2);
            tableLayoutPanel1.Controls.Add(edit_RTCTime, 4, 2);
            tableLayoutPanel1.Controls.Add(Lbl_PostingTime, 0, 3);
            tableLayoutPanel1.Controls.Add(edit_PostingTime, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_PPR, 3, 3);
            tableLayoutPanel1.Controls.Add(edit_PPR, 4, 3);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 175);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_DeviceConfigHeader
            // 
            Lbl_DeviceConfigHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_DeviceConfigHeader, 6);
            Lbl_DeviceConfigHeader.Dock = DockStyle.Fill;
            Lbl_DeviceConfigHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceConfigHeader.ForeColor = Color.White;
            Lbl_DeviceConfigHeader.Location = new Point(10, 16);
            Lbl_DeviceConfigHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_DeviceConfigHeader.Name = "Lbl_DeviceConfigHeader";
            Lbl_DeviceConfigHeader.Size = new Size(780, 22);
            Lbl_DeviceConfigHeader.TabIndex = 0;
            Lbl_DeviceConfigHeader.Text = "Device Configuration";
            Lbl_DeviceConfigHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_DeviceIP
            // 
            Lbl_DeviceIP.Anchor = AnchorStyles.Right;
            Lbl_DeviceIP.AutoSize = true;
            Lbl_DeviceIP.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceIP.Location = new Point(56, 49);
            Lbl_DeviceIP.Name = "Lbl_DeviceIP";
            Lbl_DeviceIP.Size = new Size(65, 18);
            Lbl_DeviceIP.TabIndex = 1;
            Lbl_DeviceIP.Text = "Device IP";
            // 
            // edit_DeviceIP
            // 
            edit_DeviceIP.Dock = DockStyle.Fill;
            edit_DeviceIP.Enabled = false;
            edit_DeviceIP.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_DeviceIP.Location = new Point(127, 46);
            edit_DeviceIP.Margin = new Padding(3, 6, 8, 6);
            edit_DeviceIP.MaxLength = 32;
            edit_DeviceIP.Name = "edit_DeviceIP";
            edit_DeviceIP.Size = new Size(231, 26);
            edit_DeviceIP.TabIndex = 2;
            edit_DeviceIP.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DevicePort
            // 
            Lbl_DevicePort.Anchor = AnchorStyles.Right;
            Lbl_DevicePort.AutoSize = true;
            Lbl_DevicePort.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DevicePort.Location = new Point(417, 49);
            Lbl_DevicePort.Name = "Lbl_DevicePort";
            Lbl_DevicePort.Size = new Size(79, 18);
            Lbl_DevicePort.TabIndex = 3;
            Lbl_DevicePort.Text = "Device Port";
            // 
            // edit_DevicePort
            // 
            edit_DevicePort.Dock = DockStyle.Fill;
            edit_DevicePort.Enabled = false;
            edit_DevicePort.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_DevicePort.Location = new Point(502, 46);
            edit_DevicePort.Margin = new Padding(3, 6, 8, 6);
            edit_DevicePort.MaxLength = 32;
            edit_DevicePort.Name = "edit_DevicePort";
            edit_DevicePort.Size = new Size(231, 26);
            edit_DevicePort.TabIndex = 4;
            edit_DevicePort.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DeviceGateway
            // 
            Lbl_DeviceGateway.Anchor = AnchorStyles.Right;
            Lbl_DeviceGateway.AutoSize = true;
            Lbl_DeviceGateway.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceGateway.Location = new Point(13, 86);
            Lbl_DeviceGateway.Name = "Lbl_DeviceGateway";
            Lbl_DeviceGateway.Size = new Size(108, 18);
            Lbl_DeviceGateway.TabIndex = 5;
            Lbl_DeviceGateway.Text = "Device Gateway";
            // 
            // edit_DeviceGateway
            // 
            edit_DeviceGateway.Dock = DockStyle.Fill;
            edit_DeviceGateway.Enabled = false;
            edit_DeviceGateway.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_DeviceGateway.Location = new Point(127, 83);
            edit_DeviceGateway.Margin = new Padding(3, 6, 8, 6);
            edit_DeviceGateway.MaxLength = 32;
            edit_DeviceGateway.Name = "edit_DeviceGateway";
            edit_DeviceGateway.Size = new Size(231, 26);
            edit_DeviceGateway.TabIndex = 6;
            edit_DeviceGateway.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_RTCTime
            // 
            Lbl_RTCTime.Anchor = AnchorStyles.Right;
            Lbl_RTCTime.AutoSize = true;
            Lbl_RTCTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RTCTime.Location = new Point(431, 86);
            Lbl_RTCTime.Name = "Lbl_RTCTime";
            Lbl_RTCTime.Size = new Size(65, 18);
            Lbl_RTCTime.TabIndex = 7;
            Lbl_RTCTime.Text = "RTC Time";
            // 
            // edit_RTCTime
            // 
            edit_RTCTime.Dock = DockStyle.Fill;
            edit_RTCTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_RTCTime.Location = new Point(502, 83);
            edit_RTCTime.Margin = new Padding(3, 6, 8, 6);
            edit_RTCTime.MaxLength = 32;
            edit_RTCTime.Name = "edit_RTCTime";
            edit_RTCTime.Size = new Size(231, 26);
            edit_RTCTime.TabIndex = 8;
            edit_RTCTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_PostingTime
            // 
            Lbl_PostingTime.Anchor = AnchorStyles.Right;
            Lbl_PostingTime.AutoSize = true;
            Lbl_PostingTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PostingTime.Location = new Point(33, 123);
            Lbl_PostingTime.Name = "Lbl_PostingTime";
            Lbl_PostingTime.Size = new Size(88, 18);
            Lbl_PostingTime.TabIndex = 9;
            Lbl_PostingTime.Text = "Posting Time";
            // 
            // edit_PostingTime
            // 
            edit_PostingTime.Dock = DockStyle.Fill;
            edit_PostingTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_PostingTime.Location = new Point(127, 120);
            edit_PostingTime.Margin = new Padding(3, 6, 8, 6);
            edit_PostingTime.MaxLength = 32;
            edit_PostingTime.Name = "edit_PostingTime";
            edit_PostingTime.Size = new Size(231, 26);
            edit_PostingTime.TabIndex = 10;
            edit_PostingTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_PPR
            // 
            Lbl_PPR.Anchor = AnchorStyles.Right;
            Lbl_PPR.AutoSize = true;
            Lbl_PPR.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PPR.Location = new Point(464, 123);
            Lbl_PPR.Name = "Lbl_PPR";
            Lbl_PPR.Size = new Size(32, 18);
            Lbl_PPR.TabIndex = 11;
            Lbl_PPR.Text = "PPR";
            // 
            // edit_PPR
            // 
            edit_PPR.Dock = DockStyle.Fill;
            edit_PPR.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_PPR.Location = new Point(502, 120);
            edit_PPR.Margin = new Padding(3, 6, 8, 6);
            edit_PPR.MaxLength = 32;
            edit_PPR.Name = "edit_PPR";
            edit_PPR.Size = new Size(231, 26);
            edit_PPR.TabIndex = 12;
            edit_PPR.TextChanged += TextBox_TextChanged;
            // 
            // DeviceIP_Label
            // 
            DeviceIP_Label.AutoSize = true;
            DeviceIP_Label.Location = new Point(0, 0);
            DeviceIP_Label.Name = "DeviceIP_Label";
            DeviceIP_Label.Size = new Size(100, 23);
            DeviceIP_Label.TabIndex = 20;
            DeviceIP_Label.Visible = false;
            // 
            // DevicePort_Label
            // 
            DevicePort_Label.AutoSize = true;
            DevicePort_Label.Location = new Point(0, 0);
            DevicePort_Label.Name = "DevicePort_Label";
            DevicePort_Label.Size = new Size(100, 23);
            DevicePort_Label.TabIndex = 21;
            DevicePort_Label.Visible = false;
            // 
            // DeviceGateway_label
            // 
            DeviceGateway_label.AutoSize = true;
            DeviceGateway_label.Location = new Point(0, 0);
            DeviceGateway_label.Name = "DeviceGateway_label";
            DeviceGateway_label.Size = new Size(100, 23);
            DeviceGateway_label.TabIndex = 22;
            DeviceGateway_label.Visible = false;
            // 
            // RTCTime_Label
            // 
            RTCTime_Label.AutoSize = true;
            RTCTime_Label.Location = new Point(0, 0);
            RTCTime_Label.Name = "RTCTime_Label";
            RTCTime_Label.Size = new Size(100, 23);
            RTCTime_Label.TabIndex = 23;
            RTCTime_Label.Visible = false;
            // 
            // PostingTime_Label
            // 
            PostingTime_Label.AutoSize = true;
            PostingTime_Label.Location = new Point(0, 0);
            PostingTime_Label.Name = "PostingTime_Label";
            PostingTime_Label.Size = new Size(100, 23);
            PostingTime_Label.TabIndex = 24;
            PostingTime_Label.Visible = false;
            // 
            // DeviceConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "DeviceConfigControl";
            Size = new Size(800, 624);
            Load += DeviceConfigControl_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        private Label Lbl_DeviceConfigHeader;

        private Label Lbl_DeviceIP; private TextBox edit_DeviceIP;
        private Label Lbl_DevicePort; private TextBox edit_DevicePort;
        private Label Lbl_DeviceGateway; private TextBox edit_DeviceGateway;
        private Label Lbl_RTCTime; private TextBox edit_RTCTime;
        private Label Lbl_PostingTime; private TextBox edit_PostingTime;
        private Label Lbl_PPR; private TextBox edit_PPR;

        private Label DeviceIP_Label;
        private Label DevicePort_Label;
        private Label DeviceGateway_label;
        private Label RTCTime_Label;
        private Label PostingTime_Label;
    }
}