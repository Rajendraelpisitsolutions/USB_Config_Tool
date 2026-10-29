namespace Device_Config_Tool
{
    partial class ConfigTab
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigTab));
            panel4 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            btn_DeviceInfo = new Button();
            Btn_DeviceConfig = new Button();
            btn_GSMConfig = new Button();
            btn_ModConfig = new Button();
            btn_ModbusConfig = new Button();
            btn_ElapsedConfig = new Button();
            btn_AppConfig = new Button();
            btn_Logging = new Button();
            btn_Update = new Button();
            btn_VasConfig = new Button();
            btn_ADCTest = new Button();
            btn_SignalConfig = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            lbl_status = new Label();
            label1 = new Label();
            panel1 = new Panel();
            splitContainer2 = new SplitContainer();
            splitContainer3 = new SplitContainer();
            Link_AboutMore = new LinkLabel();
            panel3 = new Panel();
            panel2 = new Panel();
            panel4.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.SuspendLayout();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.Controls.Add(tableLayoutPanel2);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1305, 41);
            panel4.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 13;
            // Each tab gets a share of the strip proportional to its own caption, so the whole
            // width is used and no caption is cut. Equal 12% slices gave every button the same room
            // whatever its text — the strip read "Device", "Network", "ElapsedTim", "Applicatio"
            // with no way to tell them apart — and sizing each to its caption instead left the
            // surplus pooled in the far-right column. Percent shares spend that surplus on the tabs.
            //
            // The weight is the caption's own width plus a fixed 30, which keeps a short caption
            // like "VAS" from collapsing to a sliver. Text scales uniformly with UiScaler.Factor,
            // so the proportions - and the headroom - hold at every screen size.
            // Written out one per line rather than as a loop: the Windows Forms designer parses
            // InitializeComponent itself and refuses to open a form whose generated code contains
            // control flow, which is why it reported "the designer cannot process the code".
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 108F));   // Device Info
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 122F));   // Device Config
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 134F));   // Network Config
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 131F));   // Modbus Config
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 117F));   // ElapsedTime
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 151F));   // Application Config
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));    // VAS
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 104F));   // N58 Config
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 117F));   // Signal Config
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));    // Logging
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84F));    // Update
            // The status area and the icon take exactly what they need, so the tabs get the rest.
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel2.Controls.Add(btn_DeviceInfo, 0, 0);
            tableLayoutPanel2.Controls.Add(Btn_DeviceConfig, 1, 0);
            tableLayoutPanel2.Controls.Add(btn_GSMConfig, 2, 0);
            tableLayoutPanel2.Controls.Add(btn_ModbusConfig, 3, 0);
            tableLayoutPanel2.Controls.Add(btn_ElapsedConfig, 4, 0);
            tableLayoutPanel2.Controls.Add(btn_AppConfig, 5, 0);
            tableLayoutPanel2.Controls.Add(btn_VasConfig, 6, 0);
            tableLayoutPanel2.Controls.Add(btn_ModConfig, 7, 0);
            tableLayoutPanel2.Controls.Add(btn_SignalConfig, 8, 0);
            tableLayoutPanel2.Controls.Add(btn_Logging, 9, 0);
            tableLayoutPanel2.Controls.Add(btn_Update, 10, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel1, 11, 0);
            tableLayoutPanel2.Controls.Add(panel1, 12, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel2.Size = new Size(1305, 41);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btn_DeviceInfo
            // 
            btn_DeviceInfo.Dock = DockStyle.Top;
            btn_DeviceInfo.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_DeviceInfo.Location = new Point(0, 0);
            btn_DeviceInfo.Margin = new Padding(0);
            btn_DeviceInfo.Padding = new Padding(2, 0, 2, 0);
            btn_DeviceInfo.Name = "btn_DeviceInfo";
            btn_DeviceInfo.Size = new Size(122, 32);
            btn_DeviceInfo.TabIndex = 0;
            btn_DeviceInfo.Text = "Device Info";
            btn_DeviceInfo.TextAlign = ContentAlignment.TopCenter;
            btn_DeviceInfo.UseVisualStyleBackColor = true;
            btn_DeviceInfo.Click += btn_DeviceInfo_Click;
            // 
            // Btn_DeviceConfig
            // 
            Btn_DeviceConfig.Dock = DockStyle.Top;
            Btn_DeviceConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Btn_DeviceConfig.Location = new Point(122, 0);
            Btn_DeviceConfig.Margin = new Padding(0);
            Btn_DeviceConfig.Padding = new Padding(2, 0, 2, 0);
            Btn_DeviceConfig.Name = "Btn_DeviceConfig";
            Btn_DeviceConfig.Size = new Size(122, 32);
            Btn_DeviceConfig.TabIndex = 1;
            Btn_DeviceConfig.Text = "Device Config";
            Btn_DeviceConfig.TextAlign = ContentAlignment.TopCenter;
            Btn_DeviceConfig.UseVisualStyleBackColor = true;
            Btn_DeviceConfig.Click += Btn_DeviceConfig_Click;
            // 
            // btn_GSMConfig
            // 
            btn_GSMConfig.Dock = DockStyle.Top;
            btn_GSMConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_GSMConfig.Location = new Point(244, 0);
            btn_GSMConfig.Margin = new Padding(0);
            btn_GSMConfig.Padding = new Padding(2, 0, 2, 0);
            btn_GSMConfig.Name = "btn_GSMConfig";
            btn_GSMConfig.Size = new Size(122, 32);
            btn_GSMConfig.TabIndex = 2;
            btn_GSMConfig.Text = "Network Config";
            btn_GSMConfig.TextAlign = ContentAlignment.TopCenter;
            btn_GSMConfig.UseVisualStyleBackColor = true;
            btn_GSMConfig.Visible = false;
            btn_GSMConfig.Click += btn_GSMConfig_Click;
            // 
            // btn_ModbusConfig
            // 
            btn_ModbusConfig.Dock = DockStyle.Top;
            btn_ModbusConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ModbusConfig.Location = new Point(366, 0);
            btn_ModbusConfig.Margin = new Padding(0);
            btn_ModbusConfig.Padding = new Padding(2, 0, 2, 0);
            btn_ModbusConfig.Name = "btn_ModbusConfig";
            btn_ModbusConfig.Size = new Size(122, 32);
            btn_ModbusConfig.TabIndex = 3;
            btn_ModbusConfig.Text = "Modbus Config";
            btn_ModbusConfig.TextAlign = ContentAlignment.TopCenter;
            btn_ModbusConfig.UseVisualStyleBackColor = true;
            btn_ModbusConfig.Visible = false;
            btn_ModbusConfig.Click += btn_ModbusConfig_Click;
            // 
            // btn_ElapsedConfig
            // 
            btn_ElapsedConfig.Dock = DockStyle.Top;
            btn_ElapsedConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ElapsedConfig.Location = new Point(488, 0);
            btn_ElapsedConfig.Margin = new Padding(0);
            btn_ElapsedConfig.Padding = new Padding(2, 0, 2, 0);
            btn_ElapsedConfig.Name = "btn_ElapsedConfig";
            btn_ElapsedConfig.Size = new Size(122, 32);
            btn_ElapsedConfig.TabIndex = 3;
            btn_ElapsedConfig.Text = "ElapsedTime";
            btn_ElapsedConfig.TextAlign = ContentAlignment.TopCenter;
            btn_ElapsedConfig.UseVisualStyleBackColor = true;
            btn_ElapsedConfig.Visible = false;
            btn_ElapsedConfig.Click += btn_Elapsed_Click;
            // 
            // btn_AppConfig
            // 
            btn_AppConfig.Dock = DockStyle.Top;
            btn_AppConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_AppConfig.Location = new Point(610, 0);
            btn_AppConfig.Margin = new Padding(0);
            btn_AppConfig.Padding = new Padding(2, 0, 2, 0);
            btn_AppConfig.Name = "btn_AppConfig";
            btn_AppConfig.Size = new Size(122, 32);
            btn_AppConfig.TabIndex = 3;
            btn_AppConfig.Text = "Application Config";
            btn_AppConfig.TextAlign = ContentAlignment.TopCenter;
            btn_AppConfig.UseVisualStyleBackColor = true;
            btn_AppConfig.Visible = false;
            btn_AppConfig.Click += btn_App_Click;
            // 
            // btn_VasConfig
            // 
            btn_VasConfig.Dock = DockStyle.Top;
            btn_VasConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_VasConfig.Location = new Point(610, 0);
            btn_VasConfig.Margin = new Padding(0);
            btn_VasConfig.Padding = new Padding(2, 0, 2, 0);
            btn_VasConfig.Name = "btn_VasConfig";
            btn_VasConfig.Size = new Size(122, 32);
            btn_VasConfig.TabIndex = 3;
            btn_VasConfig.Text = "VAS";
            btn_VasConfig.TextAlign = ContentAlignment.TopCenter;
            btn_VasConfig.UseVisualStyleBackColor = true;
            btn_VasConfig.Visible = false;
            btn_VasConfig.Click += btn_Vas_Click;
            // 
            // btn_ModConfig
            // 
            btn_ModConfig.Dock = DockStyle.Top;
            btn_ModConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ModConfig.Location = new Point(610, 0);
            btn_ModConfig.Margin = new Padding(0);
            btn_ModConfig.Padding = new Padding(2, 0, 2, 0);
            btn_ModConfig.Name = "btn_ModConfig";
            btn_ModConfig.Size = new Size(122, 32);
            btn_ModConfig.TabIndex = 3;
            btn_ModConfig.Text = "N58 Config";
            btn_ModConfig.TextAlign = ContentAlignment.TopCenter;
            btn_ModConfig.UseVisualStyleBackColor = true;
            btn_ModConfig.Visible = false;
            btn_ModConfig.Click += btn_ModConfig_Click;
            //
            // btn_ModConfig
            // 
            btn_SignalConfig.Dock = DockStyle.Top;
            btn_SignalConfig.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_SignalConfig.Location = new Point(610, 0);
            btn_SignalConfig.Margin = new Padding(0);
            btn_SignalConfig.Padding = new Padding(2, 0, 2, 0);
            btn_SignalConfig.Name = "btn_SignalConfig";
            btn_SignalConfig.Size = new Size(122, 32);
            btn_SignalConfig.TabIndex = 3;
            btn_SignalConfig.Text = "Signal Config";
            btn_SignalConfig.TextAlign = ContentAlignment.TopCenter;
            btn_SignalConfig.UseVisualStyleBackColor = true;
            btn_SignalConfig.Visible = false;
            btn_SignalConfig.Click += btn_SignalConfig_Click;
            //
            // btn_Logging
            // 
            // 
            // btn_Logging
            // 
            btn_Logging.Dock = DockStyle.Top;
            btn_Logging.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Logging.Location = new Point(732, 0);
            btn_Logging.Margin = new Padding(0);
            btn_Logging.Padding = new Padding(2, 0, 2, 0);
            btn_Logging.Name = "btn_Logging";
            btn_Logging.Size = new Size(122, 32);
            btn_Logging.TabIndex = 3;
            btn_Logging.Text = "Logging";
            btn_Logging.TextAlign = ContentAlignment.TopCenter;
            btn_Logging.UseVisualStyleBackColor = true;
            btn_Logging.Visible = false;
            btn_Logging.Click += btn_Logging_Click;
            // 
            // btn_Update
            // 
            btn_Update.Dock = DockStyle.Top;
            btn_Update.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Update.Location = new Point(854, 0);
            btn_Update.Margin = new Padding(0);
            btn_Update.Padding = new Padding(2, 0, 2, 0);
            btn_Update.Name = "btn_Update";
            btn_Update.Size = new Size(122, 32);
            btn_Update.TabIndex = 5;
            btn_Update.Text = "Update";
            btn_Update.UseVisualStyleBackColor = true;
            btn_Update.Visible = false;
            btn_Update.Click += Btn_Update_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            // "DeviceStatus :" and the status word each take the width they need. Split 50/50 they
            // were given 44px apiece and rendered as "Dev" and "Con".
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.Controls.Add(lbl_status, 1, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            // Shrink to the two labels. Held at its 285px design width the panel left a gap of
            // roughly 70px between the status word and the user icon, because the labels only need
            // about 213px and the surplus sat inside the panel.
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(979, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(285, 35);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // lbl_status
            // 
            lbl_status.AutoSize = true;
            // Anchored, not docked. Dock = Top took the width from the cell and left only AutoSize
            // for the height, then the 16px bottom margin squeezed that height inside the 41px row,
            // so the text was given 15px where it needs 19 and the glyphs were cut off at the
            // bottom. Anchoring left lets AutoSize decide both dimensions and centres it in the row.
            lbl_status.Anchor = AnchorStyles.Left;
            lbl_status.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_status.Location = new Point(142, 4);
            lbl_status.Margin = new Padding(0, 0, 6, 0);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(139, 15);
            lbl_status.TabIndex = 1;
            lbl_status.Text = "NotConnected";
            lbl_status.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Anchor = AnchorStyles.Left;
            label1.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(4, 4);
            label1.Margin = new Padding(4, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(136, 17);
            label1.TabIndex = 2;
            label1.Text = "DeviceStatus :";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Location = new Point(1270, 3);
            panel1.Margin = new Padding(3, 3, 6, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(19, 29);
            panel1.TabIndex = 3;
            panel1.MouseDown += panel1_MouseDown;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 41);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(splitContainer3);
            splitContainer2.Size = new Size(1305, 408);
            splitContainer2.SplitterDistance = 620;
            splitContainer2.SplitterWidth = 1;
            splitContainer2.TabIndex = 1;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(Link_AboutMore);
            splitContainer3.Panel1.Controls.Add(panel3);
            splitContainer3.Panel1.ImeMode = ImeMode.On;
            splitContainer3.Panel1.Margin = new Padding(0, 3, 0, 3);
            splitContainer3.Panel2MinSize = 15;
            splitContainer3.Size = new Size(684, 408);
            splitContainer3.SplitterDistance = 635;
            splitContainer3.SplitterWidth = 1;
            splitContainer3.TabIndex = 0;
            // 
            // Link_AboutMore
            // 
            Link_AboutMore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Link_AboutMore.AutoSize = true;
            Link_AboutMore.Location = new Point(70, 345);
            Link_AboutMore.Name = "Link_AboutMore";
            Link_AboutMore.Size = new Size(71, 15);
            Link_AboutMore.TabIndex = 1;
            Link_AboutMore.TabStop = true;
            Link_AboutMore.Text = "About More";
            Link_AboutMore.Visible = false;
            Link_AboutMore.LinkClicked += linkLabel1_LinkClicked;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel3.BackgroundImageLayout = ImageLayout.Zoom;
            panel3.Location = new Point(534, 1);
            panel3.Margin = new Padding(1);
            panel3.Name = "panel3";
            panel3.Size = new Size(120, 60);
            panel3.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Linen;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(405, 200);
            panel2.TabIndex = 0;
            // 
            // ConfigTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(1305, 449);
            Controls.Add(splitContainer2);
            Controls.Add(panel4);
            Name = "ConfigTab";
            Text = "Device Configuration Software";
            WindowState = FormWindowState.Maximized;
            FormClosing += ConfigTab_FormClosing;
            Load += ConfigTab_Load;
            panel4.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel4;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btn_GSMConfig;
        private Button btn_DeviceInfo;
        private SplitContainer splitContainer2;
        private Panel panel1;
        private SplitContainer splitContainer3;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Button Btn_DeviceConfig;
        private Label lbl_status;
        private Panel panel3;
        private LinkLabel Link_AboutMore;
        private Button btn_Update;
        private Button btn_ModbusConfig;
        private Button btn_ElapsedConfig;
        private Button btn_AppConfig;
        private Button btn_VasConfig;
        private Button btn_ADCTest;
        private Button btn_Logging;
        private Button btn_ModConfig;
        private Button btn_SignalConfig;
    }
}