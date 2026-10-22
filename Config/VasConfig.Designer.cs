using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class VasConfig
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            Lbl_DeviceHeader = new Label();
            Lbl_DeviceName = new Label();
            txt_DeviceName = new TextBox();
            Lbl_DeviceID = new Label();
            txt_DeviceID = new TextBox();
            Lbl_ConnHeader = new Label();
            Lbl_LocalIP = new Label();
            txt_LocalIP = new TextBox();
            Lbl_RemoteIP = new Label();
            txt_RemoteIP = new TextBox();
            Lbl_LocalGateway = new Label();
            txt_LocalGateway = new TextBox();
            Lbl_LocalNetmask = new Label();
            txt_LocalNetmask = new TextBox();
            Lbl_RemotePort = new Label();
            txt_RemotePort = new TextBox();
            Lbl_Protocol = new Label();
            cmb_Protocol = new ComboBox();
            Lbl_ADCHeader = new Label();
            Lbl_Frequency = new Label();
            txt_Frequency = new TextBox();
            Lbl_IntervalMSec = new Label();
            txt_IntervalMSec = new TextBox();
            Lbl_IntervalMSecSuffix = new Label();
            Lbl_DurationMSec = new Label();
            txt_DurationMSec = new TextBox();
            Lbl_DurationMSecSuffix = new Label();
            Lbl_Channels = new Label();
            txt_Channels = new TextBox();
            Lbl_AcqTrigger = new Label();
            txt_AcqTrigger = new TextBox();
            Lbl_AcqCount = new Label();
            txt_AcqCount = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            // Label columns size to their captions. As fixed percentages they were sized for
            // an 800px design; in the real 641px pane they shrank below the caption and cut it
            // off ('Modbus Protocol', 'Acquisition Trigger', 'NonBuzz End Time'). The field
            // columns keep their percentages and absorb whatever is left.
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9F));
            tableLayoutPanel1.Controls.Add(Lbl_DeviceHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_DeviceName, 0, 1);
            tableLayoutPanel1.Controls.Add(txt_DeviceName, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_DeviceID, 3, 1);
            tableLayoutPanel1.Controls.Add(txt_DeviceID, 4, 1);
            tableLayoutPanel1.Controls.Add(Lbl_ConnHeader, 0, 2);
            tableLayoutPanel1.Controls.Add(Lbl_LocalIP, 0, 3);
            tableLayoutPanel1.Controls.Add(txt_LocalIP, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_RemoteIP, 3, 3);
            tableLayoutPanel1.Controls.Add(txt_RemoteIP, 4, 3);
            tableLayoutPanel1.Controls.Add(Lbl_LocalGateway, 0, 4);
            tableLayoutPanel1.Controls.Add(txt_LocalGateway, 1, 4);
            tableLayoutPanel1.Controls.Add(Lbl_LocalNetmask, 3, 4);
            tableLayoutPanel1.Controls.Add(txt_LocalNetmask, 4, 4);
            tableLayoutPanel1.Controls.Add(Lbl_RemotePort, 0, 5);
            tableLayoutPanel1.Controls.Add(txt_RemotePort, 1, 5);
            tableLayoutPanel1.Controls.Add(Lbl_Protocol, 3, 5);
            tableLayoutPanel1.Controls.Add(cmb_Protocol, 4, 5);
            tableLayoutPanel1.Controls.Add(Lbl_ADCHeader, 0, 6);
            tableLayoutPanel1.Controls.Add(Lbl_Frequency, 0, 7);
            tableLayoutPanel1.Controls.Add(txt_Frequency, 1, 7);
            tableLayoutPanel1.Controls.Add(Lbl_IntervalMSec, 3, 7);
            tableLayoutPanel1.Controls.Add(txt_IntervalMSec, 4, 7);
            tableLayoutPanel1.Controls.Add(Lbl_IntervalMSecSuffix, 5, 7);
            tableLayoutPanel1.Controls.Add(Lbl_DurationMSec, 0, 8);
            tableLayoutPanel1.Controls.Add(txt_DurationMSec, 1, 8);
            tableLayoutPanel1.Controls.Add(Lbl_DurationMSecSuffix, 2, 8);
            tableLayoutPanel1.Controls.Add(Lbl_Channels, 3, 8);
            tableLayoutPanel1.Controls.Add(txt_Channels, 4, 8);
            tableLayoutPanel1.Controls.Add(Lbl_AcqTrigger, 0, 9);
            tableLayoutPanel1.Controls.Add(txt_AcqTrigger, 1, 9);
            tableLayoutPanel1.Controls.Add(Lbl_AcqCount, 3, 9);
            tableLayoutPanel1.Controls.Add(txt_AcqCount, 4, 9);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 11;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 550);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_DeviceHeader
            // 
            Lbl_DeviceHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_DeviceHeader, 6);
            Lbl_DeviceHeader.Dock = DockStyle.Fill;
            Lbl_DeviceHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceHeader.ForeColor = Color.White;
            Lbl_DeviceHeader.Location = new Point(10, 16);
            Lbl_DeviceHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_DeviceHeader.Name = "Lbl_DeviceHeader";
            Lbl_DeviceHeader.Size = new Size(780, 22);
            Lbl_DeviceHeader.TabIndex = 1;
            Lbl_DeviceHeader.Text = "Device";
            Lbl_DeviceHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_DeviceName
            // 
            Lbl_DeviceName.Anchor = AnchorStyles.Right;
            Lbl_DeviceName.AutoSize = true;
            Lbl_DeviceName.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceName.Location = new Point(58, 49);
            Lbl_DeviceName.Name = "Lbl_DeviceName";
            Lbl_DeviceName.Size = new Size(90, 18);
            Lbl_DeviceName.TabIndex = 20;
            Lbl_DeviceName.Text = "Device Name";
            // 
            // txt_DeviceName
            // 
            txt_DeviceName.Dock = DockStyle.Fill;
            txt_DeviceName.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_DeviceName.Location = new Point(154, 46);
            txt_DeviceName.Margin = new Padding(3, 6, 8, 6);
            txt_DeviceName.Name = "txt_DeviceName";
            txt_DeviceName.Size = new Size(173, 26);
            txt_DeviceName.TabIndex = 21;
            txt_DeviceName.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DeviceID
            // 
            Lbl_DeviceID.Anchor = AnchorStyles.Right;
            Lbl_DeviceID.AutoSize = true;
            Lbl_DeviceID.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DeviceID.Location = new Point(470, 49);
            Lbl_DeviceID.Name = "Lbl_DeviceID";
            Lbl_DeviceID.Size = new Size(66, 18);
            Lbl_DeviceID.TabIndex = 22;
            Lbl_DeviceID.Text = "Device ID";
            // 
            // txt_DeviceID
            // 
            txt_DeviceID.Dock = DockStyle.Fill;
            txt_DeviceID.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_DeviceID.Location = new Point(542, 46);
            txt_DeviceID.Margin = new Padding(3, 6, 8, 6);
            txt_DeviceID.Name = "txt_DeviceID";
            txt_DeviceID.Size = new Size(173, 26);
            txt_DeviceID.TabIndex = 23;
            txt_DeviceID.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ConnHeader
            // 
            Lbl_ConnHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_ConnHeader, 6);
            Lbl_ConnHeader.Dock = DockStyle.Fill;
            Lbl_ConnHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ConnHeader.ForeColor = Color.White;
            Lbl_ConnHeader.Location = new Point(10, 83);
            Lbl_ConnHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_ConnHeader.Name = "Lbl_ConnHeader";
            Lbl_ConnHeader.Size = new Size(780, 22);
            Lbl_ConnHeader.TabIndex = 2;
            Lbl_ConnHeader.Text = "Connectivity";
            Lbl_ConnHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_LocalIP
            // 
            Lbl_LocalIP.Anchor = AnchorStyles.Right;
            Lbl_LocalIP.AutoSize = true;
            Lbl_LocalIP.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_LocalIP.Location = new Point(94, 116);
            Lbl_LocalIP.Name = "Lbl_LocalIP";
            Lbl_LocalIP.Size = new Size(54, 18);
            Lbl_LocalIP.TabIndex = 30;
            Lbl_LocalIP.Text = "Local IP";
            // 
            // txt_LocalIP
            // 
            txt_LocalIP.Dock = DockStyle.Fill;
            txt_LocalIP.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_LocalIP.Location = new Point(154, 113);
            txt_LocalIP.Margin = new Padding(3, 6, 8, 6);
            txt_LocalIP.Name = "txt_LocalIP";
            txt_LocalIP.Size = new Size(173, 26);
            txt_LocalIP.TabIndex = 31;
            txt_LocalIP.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_RemoteIP
            // 
            Lbl_RemoteIP.Anchor = AnchorStyles.Right;
            Lbl_RemoteIP.AutoSize = true;
            Lbl_RemoteIP.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RemoteIP.Location = new Point(464, 116);
            Lbl_RemoteIP.Name = "Lbl_RemoteIP";
            Lbl_RemoteIP.Size = new Size(72, 18);
            Lbl_RemoteIP.TabIndex = 32;
            Lbl_RemoteIP.Text = "Remote IP";
            // 
            // txt_RemoteIP
            // 
            txt_RemoteIP.Dock = DockStyle.Fill;
            txt_RemoteIP.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RemoteIP.Location = new Point(542, 113);
            txt_RemoteIP.Margin = new Padding(3, 6, 8, 6);
            txt_RemoteIP.Name = "txt_RemoteIP";
            txt_RemoteIP.Size = new Size(173, 26);
            txt_RemoteIP.TabIndex = 33;
            txt_RemoteIP.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_LocalGateway
            // 
            Lbl_LocalGateway.Anchor = AnchorStyles.Right;
            Lbl_LocalGateway.AutoSize = true;
            Lbl_LocalGateway.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_LocalGateway.Location = new Point(51, 153);
            Lbl_LocalGateway.Name = "Lbl_LocalGateway";
            Lbl_LocalGateway.Size = new Size(97, 18);
            Lbl_LocalGateway.TabIndex = 34;
            Lbl_LocalGateway.Text = "Local Gateway";
            // 
            // txt_LocalGateway
            // 
            txt_LocalGateway.Dock = DockStyle.Fill;
            txt_LocalGateway.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_LocalGateway.Location = new Point(154, 150);
            txt_LocalGateway.Margin = new Padding(3, 6, 8, 6);
            txt_LocalGateway.Name = "txt_LocalGateway";
            txt_LocalGateway.Size = new Size(173, 26);
            txt_LocalGateway.TabIndex = 35;
            txt_LocalGateway.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_LocalNetmask
            // 
            Lbl_LocalNetmask.Anchor = AnchorStyles.Right;
            Lbl_LocalNetmask.AutoSize = true;
            Lbl_LocalNetmask.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_LocalNetmask.Location = new Point(439, 153);
            Lbl_LocalNetmask.Name = "Lbl_LocalNetmask";
            Lbl_LocalNetmask.Size = new Size(97, 18);
            Lbl_LocalNetmask.TabIndex = 36;
            Lbl_LocalNetmask.Text = "Local Netmask";
            // 
            // txt_LocalNetmask
            // 
            txt_LocalNetmask.Dock = DockStyle.Fill;
            txt_LocalNetmask.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_LocalNetmask.Location = new Point(542, 150);
            txt_LocalNetmask.Margin = new Padding(3, 6, 8, 6);
            txt_LocalNetmask.Name = "txt_LocalNetmask";
            txt_LocalNetmask.Size = new Size(173, 26);
            txt_LocalNetmask.TabIndex = 37;
            txt_LocalNetmask.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_RemotePort
            // 
            Lbl_RemotePort.Anchor = AnchorStyles.Right;
            Lbl_RemotePort.AutoSize = true;
            Lbl_RemotePort.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RemotePort.Location = new Point(62, 190);
            Lbl_RemotePort.Name = "Lbl_RemotePort";
            Lbl_RemotePort.Size = new Size(86, 18);
            Lbl_RemotePort.TabIndex = 38;
            Lbl_RemotePort.Text = "Remote Port";
            // 
            // txt_RemotePort
            // 
            txt_RemotePort.Dock = DockStyle.Fill;
            txt_RemotePort.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RemotePort.Location = new Point(154, 187);
            txt_RemotePort.Margin = new Padding(3, 6, 8, 6);
            txt_RemotePort.Name = "txt_RemotePort";
            txt_RemotePort.Size = new Size(173, 26);
            txt_RemotePort.TabIndex = 39;
            txt_RemotePort.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_Protocol
            // 
            Lbl_Protocol.Anchor = AnchorStyles.Right;
            Lbl_Protocol.AutoSize = true;
            Lbl_Protocol.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Protocol.Location = new Point(476, 190);
            Lbl_Protocol.Name = "Lbl_Protocol";
            Lbl_Protocol.Size = new Size(60, 18);
            Lbl_Protocol.TabIndex = 40;
            Lbl_Protocol.Text = "Protocol";
            // 
            // cmb_Protocol
            // 
            cmb_Protocol.Dock = DockStyle.Fill;
            cmb_Protocol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Protocol.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_Protocol.Items.AddRange(new object[] { "TCP", "UDP" });
            cmb_Protocol.Location = new Point(542, 187);
            cmb_Protocol.Margin = new Padding(3, 6, 8, 6);
            cmb_Protocol.Name = "cmb_Protocol";
            cmb_Protocol.Size = new Size(173, 26);
            cmb_Protocol.TabIndex = 41;
            cmb_Protocol.SelectedIndexChanged += CmbProtocol_SelectedIndexChanged;
            // 
            // Lbl_ADCHeader
            // 
            Lbl_ADCHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_ADCHeader, 6);
            Lbl_ADCHeader.Dock = DockStyle.Fill;
            Lbl_ADCHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ADCHeader.ForeColor = Color.White;
            Lbl_ADCHeader.Location = new Point(10, 224);
            Lbl_ADCHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_ADCHeader.Name = "Lbl_ADCHeader";
            Lbl_ADCHeader.Size = new Size(780, 22);
            Lbl_ADCHeader.TabIndex = 3;
            Lbl_ADCHeader.Text = "ADC";
            Lbl_ADCHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_Frequency
            // 
            Lbl_Frequency.Anchor = AnchorStyles.Right;
            Lbl_Frequency.AutoSize = true;
            Lbl_Frequency.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Frequency.Location = new Point(75, 257);
            Lbl_Frequency.Name = "Lbl_Frequency";
            Lbl_Frequency.Size = new Size(73, 18);
            Lbl_Frequency.TabIndex = 50;
            Lbl_Frequency.Text = "Frequency";
            // 
            // txt_Frequency
            // 
            txt_Frequency.Dock = DockStyle.Fill;
            txt_Frequency.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Frequency.Location = new Point(154, 254);
            txt_Frequency.Margin = new Padding(3, 6, 8, 6);
            txt_Frequency.Name = "txt_Frequency";
            txt_Frequency.Size = new Size(173, 26);
            txt_Frequency.TabIndex = 51;
            txt_Frequency.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_IntervalMSec
            // 
            Lbl_IntervalMSec.Anchor = AnchorStyles.Right;
            Lbl_IntervalMSec.AutoSize = true;
            Lbl_IntervalMSec.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_IntervalMSec.Location = new Point(480, 257);
            Lbl_IntervalMSec.Name = "Lbl_IntervalMSec";
            Lbl_IntervalMSec.Size = new Size(56, 18);
            Lbl_IntervalMSec.TabIndex = 52;
            Lbl_IntervalMSec.Text = "Interval";
            // 
            // txt_IntervalMSec
            // 
            txt_IntervalMSec.Dock = DockStyle.Fill;
            txt_IntervalMSec.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_IntervalMSec.Location = new Point(542, 254);
            txt_IntervalMSec.Margin = new Padding(3, 6, 3, 6);
            txt_IntervalMSec.Name = "txt_IntervalMSec";
            txt_IntervalMSec.Size = new Size(178, 26);
            txt_IntervalMSec.TabIndex = 53;
            txt_IntervalMSec.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_IntervalMSecSuffix
            // 
            Lbl_IntervalMSecSuffix.Anchor = AnchorStyles.Left;
            Lbl_IntervalMSecSuffix.AutoSize = true;
            Lbl_IntervalMSecSuffix.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Lbl_IntervalMSecSuffix.ForeColor = Color.DimGray;
            Lbl_IntervalMSecSuffix.Location = new Point(726, 257);
            Lbl_IntervalMSecSuffix.Margin = new Padding(3, 0, 0, 0);
            Lbl_IntervalMSecSuffix.Name = "Lbl_IntervalMSecSuffix";
            Lbl_IntervalMSecSuffix.Size = new Size(41, 18);
            Lbl_IntervalMSecSuffix.TabIndex = 58;
            Lbl_IntervalMSecSuffix.Text = "Sec";
            Lbl_IntervalMSecSuffix.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_DurationMSec
            // 
            Lbl_DurationMSec.Anchor = AnchorStyles.Right;
            Lbl_DurationMSec.AutoSize = true;
            Lbl_DurationMSec.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DurationMSec.Location = new Point(86, 294);
            Lbl_DurationMSec.Name = "Lbl_DurationMSec";
            Lbl_DurationMSec.Size = new Size(62, 18);
            Lbl_DurationMSec.TabIndex = 54;
            Lbl_DurationMSec.Text = "Duration";
            // 
            // txt_DurationMSec
            // 
            txt_DurationMSec.Dock = DockStyle.Fill;
            txt_DurationMSec.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_DurationMSec.Location = new Point(154, 291);
            txt_DurationMSec.Margin = new Padding(3, 6, 3, 6);
            txt_DurationMSec.Name = "txt_DurationMSec";
            txt_DurationMSec.Size = new Size(178, 26);
            txt_DurationMSec.TabIndex = 55;
            txt_DurationMSec.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DurationMSecSuffix
            // 
            Lbl_DurationMSecSuffix.Anchor = AnchorStyles.Left;
            // AutoSize like the Interval suffix, so the unit is not clipped once the UI is scaled up
            Lbl_DurationMSecSuffix.AutoSize = true;
            Lbl_DurationMSecSuffix.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Lbl_DurationMSecSuffix.ForeColor = Color.DimGray;
            Lbl_DurationMSecSuffix.Location = new Point(338, 295);
            Lbl_DurationMSecSuffix.Margin = new Padding(3, 0, 0, 0);
            Lbl_DurationMSecSuffix.Name = "Lbl_DurationMSecSuffix";
            Lbl_DurationMSecSuffix.Size = new Size(43, 17);
            Lbl_DurationMSecSuffix.TabIndex = 59;
            Lbl_DurationMSecSuffix.Text = "Sec";
            Lbl_DurationMSecSuffix.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_Channels
            // 
            Lbl_Channels.Anchor = AnchorStyles.Right;
            Lbl_Channels.AutoSize = true;
            Lbl_Channels.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Channels.Location = new Point(471, 294);
            Lbl_Channels.Name = "Lbl_Channels";
            Lbl_Channels.Size = new Size(65, 18);
            Lbl_Channels.TabIndex = 56;
            Lbl_Channels.Text = "Channels";
            // 
            // txt_Channels
            // 
            txt_Channels.Dock = DockStyle.Fill;
            txt_Channels.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Channels.Location = new Point(542, 291);
            txt_Channels.Margin = new Padding(3, 6, 8, 6);
            txt_Channels.Name = "txt_Channels";
            txt_Channels.Size = new Size(173, 26);
            txt_Channels.TabIndex = 57;
            txt_Channels.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_AcqTrigger
            // 
            Lbl_AcqTrigger.Anchor = AnchorStyles.Right;
            Lbl_AcqTrigger.AutoSize = true;
            Lbl_AcqTrigger.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_AcqTrigger.Location = new Point(25, 331);
            Lbl_AcqTrigger.Name = "Lbl_AcqTrigger";
            Lbl_AcqTrigger.Size = new Size(123, 18);
            Lbl_AcqTrigger.TabIndex = 60;
            Lbl_AcqTrigger.Text = "Acquisition Trigger";
            Lbl_AcqTrigger.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_AcqTrigger
            // 
            txt_AcqTrigger.Dock = DockStyle.Fill;
            txt_AcqTrigger.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_AcqTrigger.Location = new Point(154, 328);
            txt_AcqTrigger.Margin = new Padding(3, 6, 8, 6);
            txt_AcqTrigger.Name = "txt_AcqTrigger";
            txt_AcqTrigger.Size = new Size(173, 26);
            txt_AcqTrigger.TabIndex = 61;
            txt_AcqTrigger.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_AcqCount
            // 
            Lbl_AcqCount.Anchor = AnchorStyles.Right;
            Lbl_AcqCount.AutoSize = true;
            Lbl_AcqCount.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_AcqCount.Location = new Point(418, 331);
            Lbl_AcqCount.Name = "Lbl_AcqCount";
            Lbl_AcqCount.Size = new Size(118, 18);
            Lbl_AcqCount.TabIndex = 62;
            Lbl_AcqCount.Text = "Acquisition Count";
            Lbl_AcqCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_AcqCount
            // 
            txt_AcqCount.Dock = DockStyle.Fill;
            txt_AcqCount.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_AcqCount.Location = new Point(542, 328);
            txt_AcqCount.Margin = new Padding(3, 6, 8, 6);
            txt_AcqCount.Name = "txt_AcqCount";
            txt_AcqCount.Size = new Size(173, 26);
            txt_AcqCount.TabIndex = 63;
            txt_AcqCount.TextChanged += TextBox_TextChanged;
            // 
            // VasConfig
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "VasConfig";
            Size = new Size(800, 550);
            Load += VasConfig_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        private Label Lbl_DeviceHeader;
        private Label Lbl_ConnHeader;
        private Label Lbl_ADCHeader;

        private Label Lbl_DeviceName;
        private TextBox txt_DeviceName;
        private Label Lbl_DeviceID;
        private TextBox txt_DeviceID;

        private Label Lbl_LocalIP;
        private TextBox txt_LocalIP;
        private Label Lbl_RemoteIP;
        private TextBox txt_RemoteIP;
        private Label Lbl_LocalGateway;
        private TextBox txt_LocalGateway;
        private Label Lbl_LocalNetmask;
        private TextBox txt_LocalNetmask;
        private Label Lbl_RemotePort;
        private TextBox txt_RemotePort;
        private Label Lbl_Protocol;
        private ComboBox cmb_Protocol;

        private Label Lbl_Frequency;
        private TextBox txt_Frequency;
        private Label Lbl_IntervalMSec;
        private TextBox txt_IntervalMSec;
        private Label Lbl_IntervalMSecSuffix;
        private Label Lbl_DurationMSec;
        private TextBox txt_DurationMSec;
        private Label Lbl_DurationMSecSuffix;
        private Label Lbl_Channels;
        private TextBox txt_Channels;

        private Label Lbl_AcqTrigger;
        private TextBox txt_AcqTrigger;
        private Label Lbl_AcqCount;
        private TextBox txt_AcqCount;
    }
}