using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class DeviceInfocontrol
    {
        private IContainer components = null;

        // Dispose is implemented in DeviceInfocontrol.cs to avoid duplicate members.


        #region Component Designer generated code

        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            Lbl_InfoHeader = new Label();
            Lbl_DeviceId = new Label();
            edit_DeviceId = new TextBox();
            Lbl_DeviceName = new Label();
            edit_DeviceName = new TextBox();
            Lbl_SerialNo = new Label();
            edit_SerialNo = new TextBox();
            Lbl_SoftwareVersion = new Label();
            edit_SoftwareVersion = new TextBox();
            Lbl_HardwareVersion = new Label();
            edit_HardwareVersion = new TextBox();
            Lbl_FlashDate = new Label();
            edit_FlashDate = new TextBox();
            Lbl_DevPartNo = new Label();
            edit_DevicePartNo = new TextBox();
            Lbl_CustomerName = new Label();
            edit_CustomerName = new TextBox();
            Lbl_TestIdType = new Label();
            combo_TestIdType = new ComboBox();
            Lbl_TestId = new Label();
            edit_TestId = new TextBox();
            Lbl_SensorModel = new Label();
            edit_SenserModel = new TextBox();
            Lbl_CalibrationDate = new Label();
            edit_CalibrationDate = new TextBox();
            Lbl_Calibration = new Label();
            chk_Calibration = new CheckBox();
            Lbl_ReportToPendrive = new Label();
            chk_ReportToPendrive = new CheckBox();
            Lbl_SoftwareUpdate = new Label();
            combo_SoftwareUpdate = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.Controls.Add(Lbl_InfoHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_DeviceId, 0, 1);
            tableLayoutPanel1.Controls.Add(edit_DeviceId, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_DeviceName, 3, 1);
            tableLayoutPanel1.Controls.Add(edit_DeviceName, 4, 1);
            tableLayoutPanel1.Controls.Add(Lbl_SerialNo, 0, 2);
            tableLayoutPanel1.Controls.Add(edit_SerialNo, 1, 2);
            tableLayoutPanel1.Controls.Add(Lbl_SoftwareVersion, 3, 2);
            tableLayoutPanel1.Controls.Add(edit_SoftwareVersion, 4, 2);
            tableLayoutPanel1.Controls.Add(Lbl_HardwareVersion, 0, 3);
            tableLayoutPanel1.Controls.Add(edit_HardwareVersion, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_FlashDate, 3, 3);
            tableLayoutPanel1.Controls.Add(edit_FlashDate, 4, 3);
            tableLayoutPanel1.Controls.Add(Lbl_DevPartNo, 0, 4);
            tableLayoutPanel1.Controls.Add(edit_DevicePartNo, 1, 4);
            tableLayoutPanel1.Controls.Add(Lbl_CustomerName, 3, 4);
            tableLayoutPanel1.Controls.Add(edit_CustomerName, 4, 4);
            tableLayoutPanel1.Controls.Add(Lbl_TestIdType, 0, 5);
            tableLayoutPanel1.Controls.Add(combo_TestIdType, 1, 5);
            tableLayoutPanel1.Controls.Add(Lbl_TestId, 3, 5);
            tableLayoutPanel1.Controls.Add(edit_TestId, 4, 5);
            tableLayoutPanel1.Controls.Add(Lbl_SensorModel, 0, 6);
            tableLayoutPanel1.Controls.Add(edit_SenserModel, 1, 6);
            tableLayoutPanel1.Controls.Add(Lbl_CalibrationDate, 3, 6);
            tableLayoutPanel1.Controls.Add(edit_CalibrationDate, 4, 6);
            tableLayoutPanel1.Controls.Add(Lbl_Calibration, 0, 7);
            tableLayoutPanel1.Controls.Add(chk_Calibration, 1, 7);
            tableLayoutPanel1.Controls.Add(Lbl_ReportToPendrive, 3, 7);
            tableLayoutPanel1.Controls.Add(chk_ReportToPendrive, 4, 7);
            tableLayoutPanel1.Controls.Add(Lbl_SoftwareUpdate, 0, 8);
            tableLayoutPanel1.Controls.Add(combo_SoftwareUpdate, 1, 8);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 9;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.Size = new Size(800, 346);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_InfoHeader
            // 
            Lbl_InfoHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_InfoHeader, 6);
            Lbl_InfoHeader.Dock = DockStyle.Fill;
            Lbl_InfoHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_InfoHeader.ForeColor = Color.White;
            Lbl_InfoHeader.Location = new Point(10, 16);
            Lbl_InfoHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_InfoHeader.Name = "Lbl_InfoHeader";
            Lbl_InfoHeader.Size = new Size(780, 22);
            Lbl_InfoHeader.TabIndex = 0;
            Lbl_InfoHeader.Text = "Information";
            Lbl_InfoHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_DeviceId
            // 
            Lbl_DeviceId.Anchor = AnchorStyles.Right;
            Lbl_DeviceId.AutoSize = true;
            Lbl_DeviceId.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceId.Location = new Point(66, 49);
            Lbl_DeviceId.Name = "Lbl_DeviceId";
            Lbl_DeviceId.Size = new Size(65, 18);
            Lbl_DeviceId.TabIndex = 10;
            Lbl_DeviceId.Text = "Device Id";
            // 
            // edit_DeviceId
            // 
            edit_DeviceId.Dock = DockStyle.Fill;
            edit_DeviceId.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_DeviceId.Location = new Point(137, 46);
            edit_DeviceId.Margin = new Padding(3, 6, 8, 6);
            edit_DeviceId.MaxLength = 32;
            edit_DeviceId.Name = "edit_DeviceId";
            edit_DeviceId.ReadOnly = true;
            edit_DeviceId.Size = new Size(207, 26);
            edit_DeviceId.TabIndex = 11;
            edit_DeviceId.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DeviceName
            // 
            Lbl_DeviceName.Anchor = AnchorStyles.Right;
            Lbl_DeviceName.AutoSize = true;
            Lbl_DeviceName.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceName.Location = new Point(434, 49);
            Lbl_DeviceName.Name = "Lbl_DeviceName";
            Lbl_DeviceName.Size = new Size(90, 18);
            Lbl_DeviceName.TabIndex = 12;
            Lbl_DeviceName.Text = "Device Name";
            // 
            // edit_DeviceName
            // 
            edit_DeviceName.Dock = DockStyle.Fill;
            edit_DeviceName.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_DeviceName.Location = new Point(530, 46);
            edit_DeviceName.Margin = new Padding(3, 6, 8, 6);
            edit_DeviceName.MaxLength = 32;
            edit_DeviceName.Name = "edit_DeviceName";
            edit_DeviceName.Size = new Size(207, 26);
            edit_DeviceName.TabIndex = 13;
            edit_DeviceName.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_SerialNo
            // 
            Lbl_SerialNo.Anchor = AnchorStyles.Right;
            Lbl_SerialNo.AutoSize = true;
            Lbl_SerialNo.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SerialNo.Location = new Point(67, 86);
            Lbl_SerialNo.Name = "Lbl_SerialNo";
            Lbl_SerialNo.Size = new Size(64, 18);
            Lbl_SerialNo.TabIndex = 14;
            Lbl_SerialNo.Text = "Serial No";
            // 
            // edit_SerialNo
            // 
            edit_SerialNo.Dock = DockStyle.Fill;
            edit_SerialNo.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SerialNo.Location = new Point(137, 83);
            edit_SerialNo.Margin = new Padding(3, 6, 8, 6);
            edit_SerialNo.MaxLength = 32;
            edit_SerialNo.Name = "edit_SerialNo";
            edit_SerialNo.ReadOnly = true;
            edit_SerialNo.Size = new Size(207, 26);
            edit_SerialNo.TabIndex = 15;
            edit_SerialNo.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_SoftwareVersion
            // 
            Lbl_SoftwareVersion.Anchor = AnchorStyles.Right;
            Lbl_SoftwareVersion.AutoSize = true;
            Lbl_SoftwareVersion.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SoftwareVersion.Location = new Point(410, 86);
            Lbl_SoftwareVersion.Name = "Lbl_SoftwareVersion";
            Lbl_SoftwareVersion.Size = new Size(114, 18);
            Lbl_SoftwareVersion.TabIndex = 16;
            Lbl_SoftwareVersion.Text = "Software Version";
            // 
            // edit_SoftwareVersion
            // 
            edit_SoftwareVersion.Dock = DockStyle.Fill;
            edit_SoftwareVersion.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SoftwareVersion.Location = new Point(530, 83);
            edit_SoftwareVersion.Margin = new Padding(3, 6, 8, 6);
            edit_SoftwareVersion.MaxLength = 32;
            edit_SoftwareVersion.Name = "edit_SoftwareVersion";
            edit_SoftwareVersion.ReadOnly = true;
            edit_SoftwareVersion.Size = new Size(207, 26);
            edit_SoftwareVersion.TabIndex = 17;
            edit_SoftwareVersion.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_HardwareVersion
            // 
            Lbl_HardwareVersion.Anchor = AnchorStyles.Right;
            Lbl_HardwareVersion.AutoSize = true;
            Lbl_HardwareVersion.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_HardwareVersion.Location = new Point(13, 123);
            Lbl_HardwareVersion.Name = "Lbl_HardwareVersion";
            Lbl_HardwareVersion.Size = new Size(118, 18);
            Lbl_HardwareVersion.TabIndex = 18;
            Lbl_HardwareVersion.Text = "Hardware Version";
            // 
            // edit_HardwareVersion
            // 
            edit_HardwareVersion.Dock = DockStyle.Fill;
            edit_HardwareVersion.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_HardwareVersion.Location = new Point(137, 120);
            edit_HardwareVersion.Margin = new Padding(3, 6, 8, 6);
            edit_HardwareVersion.MaxLength = 32;
            edit_HardwareVersion.Name = "edit_HardwareVersion";
            edit_HardwareVersion.ReadOnly = true;
            edit_HardwareVersion.Size = new Size(207, 26);
            edit_HardwareVersion.TabIndex = 19;
            edit_HardwareVersion.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_FlashDate
            // 
            Lbl_FlashDate.Anchor = AnchorStyles.Right;
            Lbl_FlashDate.AutoSize = true;
            Lbl_FlashDate.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_FlashDate.Location = new Point(452, 123);
            Lbl_FlashDate.Name = "Lbl_FlashDate";
            Lbl_FlashDate.Size = new Size(72, 18);
            Lbl_FlashDate.TabIndex = 20;
            Lbl_FlashDate.Text = "Flash Date";
            // 
            // edit_FlashDate
            // 
            edit_FlashDate.Dock = DockStyle.Fill;
            edit_FlashDate.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_FlashDate.Location = new Point(530, 120);
            edit_FlashDate.Margin = new Padding(3, 6, 8, 6);
            edit_FlashDate.MaxLength = 32;
            edit_FlashDate.Name = "edit_FlashDate";
            edit_FlashDate.ReadOnly = true;
            edit_FlashDate.Size = new Size(207, 26);
            edit_FlashDate.TabIndex = 21;
            edit_FlashDate.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DevPartNo
            // 
            Lbl_DevPartNo.Anchor = AnchorStyles.Right;
            Lbl_DevPartNo.AutoSize = true;
            Lbl_DevPartNo.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DevPartNo.Location = new Point(32, 160);
            Lbl_DevPartNo.Name = "Lbl_DevPartNo";
            Lbl_DevPartNo.Size = new Size(99, 18);
            Lbl_DevPartNo.TabIndex = 22;
            Lbl_DevPartNo.Text = "Device Part No";
            // 
            // edit_DevicePartNo
            // 
            edit_DevicePartNo.Dock = DockStyle.Fill;
            edit_DevicePartNo.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_DevicePartNo.Location = new Point(137, 157);
            edit_DevicePartNo.Margin = new Padding(3, 6, 8, 6);
            edit_DevicePartNo.MaxLength = 32;
            edit_DevicePartNo.Name = "edit_DevicePartNo";
            edit_DevicePartNo.ReadOnly = true;
            edit_DevicePartNo.Size = new Size(207, 26);
            edit_DevicePartNo.TabIndex = 23;
            edit_DevicePartNo.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_CustomerName
            // 
            Lbl_CustomerName.Anchor = AnchorStyles.Right;
            Lbl_CustomerName.AutoSize = true;
            Lbl_CustomerName.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_CustomerName.Location = new Point(416, 160);
            Lbl_CustomerName.Name = "Lbl_CustomerName";
            Lbl_CustomerName.Size = new Size(108, 18);
            Lbl_CustomerName.TabIndex = 24;
            Lbl_CustomerName.Text = "Customer Name";
            // 
            // edit_CustomerName
            // 
            edit_CustomerName.Dock = DockStyle.Fill;
            edit_CustomerName.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_CustomerName.Location = new Point(530, 157);
            edit_CustomerName.Margin = new Padding(3, 6, 8, 6);
            edit_CustomerName.MaxLength = 32;
            edit_CustomerName.Name = "edit_CustomerName";
            edit_CustomerName.ReadOnly = true;
            edit_CustomerName.Size = new Size(207, 26);
            edit_CustomerName.TabIndex = 25;
            edit_CustomerName.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_TestIdType
            // 
            Lbl_TestIdType.Anchor = AnchorStyles.Right;
            Lbl_TestIdType.AutoSize = true;
            Lbl_TestIdType.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_TestIdType.Location = new Point(50, 197);
            Lbl_TestIdType.Name = "Lbl_TestIdType";
            Lbl_TestIdType.Size = new Size(81, 18);
            Lbl_TestIdType.TabIndex = 26;
            Lbl_TestIdType.Text = "Test Id Type";
            // 
            // combo_TestIdType
            // 
            combo_TestIdType.Dock = DockStyle.Fill;
            combo_TestIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            combo_TestIdType.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            combo_TestIdType.FormattingEnabled = true;
            combo_TestIdType.Location = new Point(137, 194);
            combo_TestIdType.Margin = new Padding(3, 6, 8, 6);
            combo_TestIdType.Name = "combo_TestIdType";
            combo_TestIdType.Size = new Size(207, 26);
            combo_TestIdType.TabIndex = 27;
            combo_TestIdType.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_TestId
            // 
            Lbl_TestId.Anchor = AnchorStyles.Right;
            Lbl_TestId.AutoSize = true;
            Lbl_TestId.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_TestId.Location = new Point(476, 197);
            Lbl_TestId.Name = "Lbl_TestId";
            Lbl_TestId.Size = new Size(48, 18);
            Lbl_TestId.TabIndex = 28;
            Lbl_TestId.Text = "Test Id";
            // 
            // edit_TestId
            // 
            edit_TestId.Dock = DockStyle.Fill;
            edit_TestId.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_TestId.Location = new Point(530, 194);
            edit_TestId.Margin = new Padding(3, 6, 8, 6);
            edit_TestId.MaxLength = 32;
            edit_TestId.Name = "edit_TestId";
            edit_TestId.ReadOnly = true;
            edit_TestId.Size = new Size(207, 26);
            edit_TestId.TabIndex = 29;
            edit_TestId.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_SensorModel
            // 
            Lbl_SensorModel.Anchor = AnchorStyles.Right;
            Lbl_SensorModel.AutoSize = true;
            Lbl_SensorModel.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SensorModel.Location = new Point(37, 234);
            Lbl_SensorModel.Name = "Lbl_SensorModel";
            Lbl_SensorModel.Size = new Size(94, 18);
            Lbl_SensorModel.TabIndex = 30;
            Lbl_SensorModel.Text = "Sensor Model";
            // 
            // edit_SenserModel
            // 
            edit_SenserModel.Dock = DockStyle.Fill;
            edit_SenserModel.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SenserModel.Location = new Point(137, 231);
            edit_SenserModel.Margin = new Padding(3, 6, 8, 6);
            edit_SenserModel.MaxLength = 32;
            edit_SenserModel.Name = "edit_SenserModel";
            edit_SenserModel.ReadOnly = true;
            edit_SenserModel.Size = new Size(207, 26);
            edit_SenserModel.TabIndex = 31;
            edit_SenserModel.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_CalibrationDate
            // 
            Lbl_CalibrationDate.Anchor = AnchorStyles.Right;
            Lbl_CalibrationDate.AutoSize = true;
            Lbl_CalibrationDate.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_CalibrationDate.Location = new Point(416, 234);
            Lbl_CalibrationDate.Name = "Lbl_CalibrationDate";
            Lbl_CalibrationDate.Size = new Size(108, 18);
            Lbl_CalibrationDate.TabIndex = 32;
            Lbl_CalibrationDate.Text = "Calibration Date";
            // 
            // edit_CalibrationDate
            // 
            edit_CalibrationDate.Dock = DockStyle.Fill;
            edit_CalibrationDate.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_CalibrationDate.Location = new Point(530, 231);
            edit_CalibrationDate.Margin = new Padding(3, 6, 8, 6);
            edit_CalibrationDate.MaxLength = 32;
            edit_CalibrationDate.Name = "edit_CalibrationDate";
            edit_CalibrationDate.ReadOnly = true;
            edit_CalibrationDate.Size = new Size(207, 26);
            edit_CalibrationDate.TabIndex = 33;
            edit_CalibrationDate.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_Calibration
            // 
            Lbl_Calibration.Anchor = AnchorStyles.Right;
            Lbl_Calibration.AutoSize = true;
            Lbl_Calibration.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Calibration.Location = new Point(55, 271);
            Lbl_Calibration.Name = "Lbl_Calibration";
            Lbl_Calibration.Size = new Size(76, 18);
            Lbl_Calibration.TabIndex = 34;
            Lbl_Calibration.Text = "Calibration";
            // 
            // chk_Calibration
            // 
            chk_Calibration.Anchor = AnchorStyles.Left;
            chk_Calibration.AutoSize = true;
            chk_Calibration.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            chk_Calibration.Location = new Point(137, 273);
            chk_Calibration.Margin = new Padding(3, 6, 8, 6);
            chk_Calibration.Name = "chk_Calibration";
            chk_Calibration.Size = new Size(15, 14);
            chk_Calibration.TabIndex = 35;
            chk_Calibration.UseVisualStyleBackColor = true;
            chk_Calibration.CheckedChanged += ChkReportToPendrive_CheckedChanged;
            // 
            // Lbl_ReportToPendrive
            // 
            Lbl_ReportToPendrive.Anchor = AnchorStyles.Right;
            Lbl_ReportToPendrive.AutoSize = true;
            Lbl_ReportToPendrive.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ReportToPendrive.Location = new Point(398, 271);
            Lbl_ReportToPendrive.Name = "Lbl_ReportToPendrive";
            Lbl_ReportToPendrive.Size = new Size(126, 18);
            Lbl_ReportToPendrive.TabIndex = 36;
            Lbl_ReportToPendrive.Text = "Report To Pendrive";
            // 
            // chk_ReportToPendrive
            // 
            chk_ReportToPendrive.Anchor = AnchorStyles.Left;
            chk_ReportToPendrive.AutoSize = true;
            chk_ReportToPendrive.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            chk_ReportToPendrive.Location = new Point(530, 273);
            chk_ReportToPendrive.Margin = new Padding(3, 6, 8, 6);
            chk_ReportToPendrive.Name = "chk_ReportToPendrive";
            chk_ReportToPendrive.Size = new Size(15, 14);
            chk_ReportToPendrive.TabIndex = 37;
            chk_ReportToPendrive.UseVisualStyleBackColor = true;
            chk_ReportToPendrive.CheckedChanged += CalibrationChkBox_CheckedChanged;
            // 
            // Lbl_SoftwareUpdate
            // 
            Lbl_SoftwareUpdate.Anchor = AnchorStyles.Right;
            Lbl_SoftwareUpdate.AutoSize = true;
            Lbl_SoftwareUpdate.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SoftwareUpdate.Location = new Point(18, 308);
            Lbl_SoftwareUpdate.Name = "Lbl_SoftwareUpdate";
            Lbl_SoftwareUpdate.Size = new Size(113, 18);
            Lbl_SoftwareUpdate.TabIndex = 38;
            Lbl_SoftwareUpdate.Text = "Software Update";
            // 
            // combo_SoftwareUpdate
            //
            combo_SoftwareUpdate.Dock = DockStyle.Fill;
            combo_SoftwareUpdate.DropDownStyle = ComboBoxStyle.DropDownList;
            combo_SoftwareUpdate.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            combo_SoftwareUpdate.FormattingEnabled = true;
            combo_SoftwareUpdate.Location = new Point(137, 305);
            combo_SoftwareUpdate.Margin = new Padding(3, 6, 8, 6);
            combo_SoftwareUpdate.Name = "combo_SoftwareUpdate";
            combo_SoftwareUpdate.Size = new Size(207, 26);
            combo_SoftwareUpdate.TabIndex = 39;
            combo_SoftwareUpdate.SelectedIndexChanged += ComboSoftwareUpdate_SelectedIndexChanged;
            // 
            // DeviceInfocontrol
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "DeviceInfocontrol";
            Size = new Size(800, 624);
            Load += DeviceInfocontrol_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        private Label Lbl_InfoHeader;

        private Label Lbl_DeviceId; private TextBox edit_DeviceId;
        private Label Lbl_DeviceName; private TextBox edit_DeviceName;
        private Label Lbl_SerialNo; private TextBox edit_SerialNo;
        private Label Lbl_SoftwareVersion; private TextBox edit_SoftwareVersion;
        private Label Lbl_HardwareVersion; private TextBox edit_HardwareVersion;
        private Label Lbl_FlashDate; private TextBox edit_FlashDate;
        private Label Lbl_DevPartNo; private TextBox edit_DevicePartNo;
        private Label Lbl_CustomerName; private TextBox edit_CustomerName;
        private Label Lbl_TestIdType; private ComboBox combo_TestIdType;
        private Label Lbl_TestId; private TextBox edit_TestId;
        private Label Lbl_SensorModel; private TextBox edit_SenserModel;
        private Label Lbl_CalibrationDate; private TextBox edit_CalibrationDate;
        private Label Lbl_Calibration; private CheckBox chk_Calibration;
        private Label Lbl_ReportToPendrive; private CheckBox chk_ReportToPendrive;

        // Row 8 - Software Update: caption in the label column, a Disable / Latest / Old
        // dropdown (SwUpdate 0 / 1 / 2) in the field column, styled like Test Id Type.
        private Label Lbl_SoftwareUpdate;
        private ComboBox combo_SoftwareUpdate;
    }
}