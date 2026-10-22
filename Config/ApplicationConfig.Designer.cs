using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class ApplicationConfig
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
            Lbl_AppConfigHeader = new Label();
            Lbl_CycleCount = new Label();
            edit_CycleCount = new ComboBox();
            Lbl_ScanInterval = new Label();
            edit_ScanInterval = new ComboBox();
            Lbl_LogOption = new Label();
            edit_LogOption = new ComboBox();
            Lbl_TestStandard = new Label();
            edit_TestStandard = new ComboBox();
            Lbl_ThreadManager = new Label();
            edit_ThreadManager = new CheckBox();
            CycleCount_Label = new Label();
            ScanInterval_Label = new Label();
            LogOption_label = new Label();
            TestStandard_label = new Label();
            ThreadManager_Label = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.Controls.Add(Lbl_AppConfigHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_CycleCount, 0, 1);
            tableLayoutPanel1.Controls.Add(edit_CycleCount, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_ScanInterval, 3, 1);
            tableLayoutPanel1.Controls.Add(edit_ScanInterval, 4, 1);
            tableLayoutPanel1.Controls.Add(Lbl_LogOption, 0, 2);
            tableLayoutPanel1.Controls.Add(edit_LogOption, 1, 2);
            tableLayoutPanel1.Controls.Add(Lbl_TestStandard, 3, 2);
            tableLayoutPanel1.Controls.Add(edit_TestStandard, 4, 2);
            tableLayoutPanel1.Controls.Add(Lbl_ThreadManager, 0, 3);
            tableLayoutPanel1.Controls.Add(edit_ThreadManager, 1, 3);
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
            // Lbl_AppConfigHeader
            // 
            Lbl_AppConfigHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_AppConfigHeader, 6);
            Lbl_AppConfigHeader.Dock = DockStyle.Fill;
            Lbl_AppConfigHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_AppConfigHeader.ForeColor = Color.White;
            Lbl_AppConfigHeader.Location = new Point(10, 16);
            Lbl_AppConfigHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_AppConfigHeader.Name = "Lbl_AppConfigHeader";
            Lbl_AppConfigHeader.Size = new Size(780, 22);
            Lbl_AppConfigHeader.TabIndex = 0;
            Lbl_AppConfigHeader.Text = "Application Configuration";
            Lbl_AppConfigHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_CycleCount
            // 
            Lbl_CycleCount.Anchor = AnchorStyles.Right;
            Lbl_CycleCount.AutoSize = true;
            Lbl_CycleCount.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_CycleCount.Location = new Point(21, 49);
            Lbl_CycleCount.Name = "Lbl_CycleCount";
            Lbl_CycleCount.Size = new Size(81, 18);
            Lbl_CycleCount.TabIndex = 1;
            Lbl_CycleCount.Text = "Cycle Count";
            // 
            // edit_CycleCount
            // 
            edit_CycleCount.Dock = DockStyle.Fill;
            edit_CycleCount.DropDownStyle = ComboBoxStyle.DropDownList;
            edit_CycleCount.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_CycleCount.Location = new Point(108, 46);
            edit_CycleCount.Margin = new Padding(3, 6, 8, 6);
            edit_CycleCount.Name = "edit_CycleCount";
            edit_CycleCount.Size = new Size(227, 26);
            edit_CycleCount.TabIndex = 2;
            edit_CycleCount.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_ScanInterval
            // 
            Lbl_ScanInterval.Anchor = AnchorStyles.Right;
            Lbl_ScanInterval.AutoSize = true;
            Lbl_ScanInterval.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ScanInterval.Location = new Point(405, 49);
            Lbl_ScanInterval.Name = "Lbl_ScanInterval";
            Lbl_ScanInterval.Size = new Size(87, 18);
            Lbl_ScanInterval.TabIndex = 3;
            Lbl_ScanInterval.Text = "Scan Interval";
            // 
            // edit_ScanInterval
            // 
            edit_ScanInterval.Dock = DockStyle.Fill;
            edit_ScanInterval.DropDownStyle = ComboBoxStyle.DropDownList;
            edit_ScanInterval.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ScanInterval.Location = new Point(498, 46);
            edit_ScanInterval.Margin = new Padding(3, 6, 8, 6);
            edit_ScanInterval.Name = "edit_ScanInterval";
            edit_ScanInterval.Size = new Size(227, 26);
            edit_ScanInterval.TabIndex = 4;
            edit_ScanInterval.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_LogOption
            // 
            Lbl_LogOption.Anchor = AnchorStyles.Right;
            Lbl_LogOption.AutoSize = true;
            Lbl_LogOption.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_LogOption.Location = new Point(27, 86);
            Lbl_LogOption.Name = "Lbl_LogOption";
            Lbl_LogOption.Size = new Size(75, 18);
            Lbl_LogOption.TabIndex = 5;
            Lbl_LogOption.Text = "Log Option";
            // 
            // edit_LogOption
            // 
            edit_LogOption.Dock = DockStyle.Fill;
            edit_LogOption.DropDownStyle = ComboBoxStyle.DropDownList;
            edit_LogOption.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_LogOption.Location = new Point(108, 83);
            edit_LogOption.Margin = new Padding(3, 6, 8, 6);
            edit_LogOption.Name = "edit_LogOption";
            edit_LogOption.Size = new Size(227, 26);
            edit_LogOption.TabIndex = 6;
            edit_LogOption.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_TestStandard
            // 
            Lbl_TestStandard.Anchor = AnchorStyles.Right;
            Lbl_TestStandard.AutoSize = true;
            Lbl_TestStandard.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_TestStandard.Location = new Point(401, 86);
            Lbl_TestStandard.Name = "Lbl_TestStandard";
            Lbl_TestStandard.Size = new Size(91, 18);
            Lbl_TestStandard.TabIndex = 7;
            Lbl_TestStandard.Text = "Test Standard";
            // 
            // edit_TestStandard
            // 
            edit_TestStandard.Dock = DockStyle.Fill;
            edit_TestStandard.DropDownStyle = ComboBoxStyle.DropDownList;
            edit_TestStandard.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_TestStandard.Location = new Point(498, 83);
            edit_TestStandard.Margin = new Padding(3, 6, 8, 6);
            edit_TestStandard.Name = "edit_TestStandard";
            edit_TestStandard.Size = new Size(227, 26);
            edit_TestStandard.TabIndex = 8;
            edit_TestStandard.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_ThreadManager
            // 
            Lbl_ThreadManager.Anchor = AnchorStyles.Right;
            Lbl_ThreadManager.AutoSize = true;
            Lbl_ThreadManager.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ThreadManager.Location = new Point(13, 123);
            Lbl_ThreadManager.Name = "Lbl_ThreadManager";
            Lbl_ThreadManager.Size = new Size(89, 18);
            Lbl_ThreadManager.TabIndex = 9;
            Lbl_ThreadManager.Text = "Menu Driven";
            // 
            // edit_ThreadManager
            // 
            edit_ThreadManager.Dock = DockStyle.Fill;
            edit_ThreadManager.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ThreadManager.Location = new Point(108, 120);
            edit_ThreadManager.Margin = new Padding(3, 6, 8, 6);
            edit_ThreadManager.Name = "edit_ThreadManager";
            edit_ThreadManager.Size = new Size(227, 25);
            edit_ThreadManager.TabIndex = 10;
            edit_ThreadManager.CheckedChanged += ChkMenu_CheckedChanged;
            // 
            // CycleCount_Label
            // 
            CycleCount_Label.AutoSize = true;
            CycleCount_Label.Location = new Point(0, 0);
            CycleCount_Label.Name = "CycleCount_Label";
            CycleCount_Label.Size = new Size(100, 23);
            CycleCount_Label.TabIndex = 20;
            CycleCount_Label.Visible = false;
            // 
            // ScanInterval_Label
            // 
            ScanInterval_Label.AutoSize = true;
            ScanInterval_Label.Location = new Point(0, 0);
            ScanInterval_Label.Name = "ScanInterval_Label";
            ScanInterval_Label.Size = new Size(100, 23);
            ScanInterval_Label.TabIndex = 21;
            ScanInterval_Label.Visible = false;
            // 
            // LogOption_label
            // 
            LogOption_label.AutoSize = true;
            LogOption_label.Location = new Point(0, 0);
            LogOption_label.Name = "LogOption_label";
            LogOption_label.Size = new Size(100, 23);
            LogOption_label.TabIndex = 22;
            LogOption_label.Visible = false;
            // 
            // TestStandard_label
            // 
            TestStandard_label.AutoSize = true;
            TestStandard_label.Location = new Point(0, 0);
            TestStandard_label.Name = "TestStandard_label";
            TestStandard_label.Size = new Size(100, 23);
            TestStandard_label.TabIndex = 23;
            TestStandard_label.Visible = false;
            // 
            // ThreadManager_Label
            // 
            ThreadManager_Label.AutoSize = true;
            ThreadManager_Label.Location = new Point(0, 0);
            ThreadManager_Label.Name = "ThreadManager_Label";
            ThreadManager_Label.Size = new Size(100, 23);
            ThreadManager_Label.TabIndex = 24;
            ThreadManager_Label.Visible = false;
            // 
            // ApplicationConfig
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "ApplicationConfig";
            Size = new Size(800, 624);
            Load += ApplicationConfig_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        private Label Lbl_AppConfigHeader;

        private Label Lbl_CycleCount; private ComboBox edit_CycleCount;
        private Label Lbl_ScanInterval; private ComboBox edit_ScanInterval;
        private Label Lbl_LogOption; private ComboBox edit_LogOption;
        private Label Lbl_TestStandard; private ComboBox edit_TestStandard;
        private Label Lbl_ThreadManager; private CheckBox edit_ThreadManager;

        private Label CycleCount_Label;
        private Label ScanInterval_Label;
        private Label LogOption_label;
        private Label TestStandard_label;
        private Label ThreadManager_Label;
    }
}