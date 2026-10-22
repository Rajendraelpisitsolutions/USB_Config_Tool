using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class ModbusConfig
    {
        private System.ComponentModel.IContainer components = null;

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
            Lbl_Protocol = new Label();
            cmb_Protocol = new ComboBox();
            Lbl_RTUHeader = new Label();
            Lbl_SlaveID = new Label();
            txt_SlaveID = new TextBox();
            Lbl_Parity = new Label();
            txt_Parity = new TextBox();
            Lbl_BaudRate = new Label();
            txt_BaudRate = new TextBox();
            Lbl_DataBit = new Label();
            txt_DataBit = new TextBox();
            Lbl_StopBit = new Label();
            txt_StopBit = new TextBox();
            Lbl_TCPHeader = new Label();
            Lbl_ServerIP = new Label();
            txt_ServerIP = new TextBox();
            Lbl_PortNo = new Label();
            txt_PortNo = new TextBox();
            Lbl_ClientServerHeader = new Label();
            Lbl_ClientServer = new Label();
            panel_ClientServer = new Panel();
            chk_Client = new CheckBox();
            chk_Server = new CheckBox();
            Lbl_PlcHeader = new Label();
            Lbl_Interval = new Label();
            txt_Interval = new TextBox();
            Lbl_PlcCount = new Label();
            cmb_PlcCount = new ComboBox();
            plcGrid = new TableLayoutPanel();
            Lbl_PlcColSlaveId = new Label();
            Lbl_PlcColFnCode = new Label();
            Lbl_PlcColStart = new Label();
            Lbl_PlcColRegisters = new Label();
            Lbl_PlcTotal = new Label();
            Lbl_PlcTotalValue = new Label();
            led_Plc1 = new Panel();
            led_Plc2 = new Panel();
            led_Plc3 = new Panel();
            led_Plc4 = new Panel();
            Lbl_PlcWarning = new Label();
            plcTotalPanel = new FlowLayoutPanel();
            Lbl_Plc1 = new Label();
            txt_Plc1_SlaveId = new TextBox();
            cmb_Plc1_FnCode = new ComboBox();
            txt_Plc1_Start = new TextBox();
            txt_Plc1_Registers = new TextBox();
            Lbl_Plc2 = new Label();
            txt_Plc2_SlaveId = new TextBox();
            cmb_Plc2_FnCode = new ComboBox();
            txt_Plc2_Start = new TextBox();
            txt_Plc2_Registers = new TextBox();
            Lbl_Plc3 = new Label();
            txt_Plc3_SlaveId = new TextBox();
            cmb_Plc3_FnCode = new ComboBox();
            txt_Plc3_Start = new TextBox();
            txt_Plc3_Registers = new TextBox();
            Lbl_Plc4 = new Label();
            txt_Plc4_SlaveId = new TextBox();
            cmb_Plc4_FnCode = new ComboBox();
            txt_Plc4_Start = new TextBox();
            txt_Plc4_Registers = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            plcGrid.SuspendLayout();
            panel_ClientServer.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.Controls.Add(Lbl_Protocol, 0, 0);
            tableLayoutPanel1.Controls.Add(cmb_Protocol, 1, 0);
            tableLayoutPanel1.Controls.Add(Lbl_RTUHeader, 0, 1);
            tableLayoutPanel1.Controls.Add(Lbl_SlaveID, 0, 2);
            tableLayoutPanel1.Controls.Add(txt_SlaveID, 1, 2);
            tableLayoutPanel1.Controls.Add(Lbl_Parity, 3, 2);
            tableLayoutPanel1.Controls.Add(txt_Parity, 4, 2);
            tableLayoutPanel1.Controls.Add(Lbl_BaudRate, 0, 3);
            tableLayoutPanel1.Controls.Add(txt_BaudRate, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_DataBit, 3, 3);
            tableLayoutPanel1.Controls.Add(txt_DataBit, 4, 3);
            tableLayoutPanel1.Controls.Add(Lbl_StopBit, 0, 4);
            tableLayoutPanel1.Controls.Add(txt_StopBit, 1, 4);
            tableLayoutPanel1.Controls.Add(Lbl_TCPHeader, 0, 5);
            tableLayoutPanel1.Controls.Add(Lbl_ServerIP, 0, 6);
            tableLayoutPanel1.Controls.Add(txt_ServerIP, 1, 6);
            tableLayoutPanel1.Controls.Add(Lbl_PortNo, 3, 6);
            tableLayoutPanel1.Controls.Add(txt_PortNo, 4, 6);
            tableLayoutPanel1.Controls.Add(Lbl_ClientServerHeader, 0, 7);
            tableLayoutPanel1.Controls.Add(Lbl_ClientServer, 0, 8);
            tableLayoutPanel1.Controls.Add(panel_ClientServer, 1, 8);
            tableLayoutPanel1.Controls.Add(Lbl_PlcHeader, 0, 9);
            tableLayoutPanel1.Controls.Add(Lbl_Interval, 0, 10);
            tableLayoutPanel1.Controls.Add(txt_Interval, 1, 10);
            tableLayoutPanel1.Controls.Add(Lbl_PlcCount, 3, 10);
            tableLayoutPanel1.Controls.Add(cmb_PlcCount, 4, 10);
            tableLayoutPanel1.Controls.Add(plcGrid, 0, 11);
            tableLayoutPanel1.Controls.Add(plcTotalPanel, 0, 12);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 13;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel1.Size = new Size(800, 610);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_Protocol
            // 
            Lbl_Protocol.Anchor = AnchorStyles.Right;
            Lbl_Protocol.AutoSize = true;
            Lbl_Protocol.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Protocol.Location = new Point(13, 19);
            Lbl_Protocol.Name = "Lbl_Protocol";
            Lbl_Protocol.Size = new Size(114, 18);
            Lbl_Protocol.TabIndex = 0;
            Lbl_Protocol.Text = "Modbus Protocol";
            // 
            // cmb_Protocol
            // 
            cmb_Protocol.Dock = DockStyle.Fill;
            cmb_Protocol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Protocol.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_Protocol.Items.AddRange(new object[] { "RTU", "TCP" });
            cmb_Protocol.Location = new Point(133, 16);
            cmb_Protocol.Margin = new Padding(3, 6, 8, 6);
            cmb_Protocol.Name = "cmb_Protocol";
            cmb_Protocol.Size = new Size(247, 26);
            cmb_Protocol.TabIndex = 0;
            cmb_Protocol.SelectedIndexChanged += cmb_Protocol_SelectedIndexChanged;
            // 
            // Lbl_RTUHeader
            // 
            Lbl_RTUHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_RTUHeader, 6);
            Lbl_RTUHeader.Dock = DockStyle.Fill;
            Lbl_RTUHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RTUHeader.ForeColor = Color.White;
            Lbl_RTUHeader.Location = new Point(10, 53);
            Lbl_RTUHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_RTUHeader.Name = "Lbl_RTUHeader";
            Lbl_RTUHeader.Size = new Size(780, 22);
            Lbl_RTUHeader.TabIndex = 1;
            Lbl_RTUHeader.Text = "RTU";
            Lbl_RTUHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_SlaveID
            // 
            Lbl_SlaveID.Anchor = AnchorStyles.Right;
            Lbl_SlaveID.AutoSize = true;
            Lbl_SlaveID.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SlaveID.Location = new Point(70, 86);
            Lbl_SlaveID.Name = "Lbl_SlaveID";
            Lbl_SlaveID.Size = new Size(57, 18);
            Lbl_SlaveID.TabIndex = 2;
            Lbl_SlaveID.Text = "Slave ID";
            // 
            // txt_SlaveID
            // 
            txt_SlaveID.Dock = DockStyle.Fill;
            txt_SlaveID.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_SlaveID.Location = new Point(133, 83);
            txt_SlaveID.Margin = new Padding(3, 6, 8, 6);
            txt_SlaveID.MaxLength = 10;
            txt_SlaveID.Name = "txt_SlaveID";
            txt_SlaveID.Size = new Size(247, 26);
            txt_SlaveID.TabIndex = 1;
            txt_SlaveID.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_Parity
            // 
            Lbl_Parity.Anchor = AnchorStyles.Right;
            Lbl_Parity.AutoSize = true;
            Lbl_Parity.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Parity.Location = new Point(443, 86);
            Lbl_Parity.Name = "Lbl_Parity";
            Lbl_Parity.Size = new Size(44, 18);
            Lbl_Parity.TabIndex = 3;
            Lbl_Parity.Text = "Parity";
            // 
            // txt_Parity
            // 
            txt_Parity.Dock = DockStyle.Fill;
            txt_Parity.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Parity.Location = new Point(493, 83);
            txt_Parity.Margin = new Padding(3, 6, 8, 6);
            txt_Parity.MaxLength = 20;
            txt_Parity.Name = "txt_Parity";
            txt_Parity.Size = new Size(247, 26);
            txt_Parity.TabIndex = 2;
            txt_Parity.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_BaudRate
            // 
            Lbl_BaudRate.Anchor = AnchorStyles.Right;
            Lbl_BaudRate.AutoSize = true;
            Lbl_BaudRate.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_BaudRate.Location = new Point(57, 123);
            Lbl_BaudRate.Name = "Lbl_BaudRate";
            Lbl_BaudRate.Size = new Size(70, 18);
            Lbl_BaudRate.TabIndex = 4;
            Lbl_BaudRate.Text = "Baud Rate";
            // 
            // txt_BaudRate
            // 
            txt_BaudRate.Dock = DockStyle.Fill;
            txt_BaudRate.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_BaudRate.Location = new Point(133, 120);
            txt_BaudRate.Margin = new Padding(3, 6, 8, 6);
            txt_BaudRate.MaxLength = 10;
            txt_BaudRate.Name = "txt_BaudRate";
            txt_BaudRate.Size = new Size(247, 26);
            txt_BaudRate.TabIndex = 3;
            txt_BaudRate.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_DataBit
            // 
            Lbl_DataBit.Anchor = AnchorStyles.Right;
            Lbl_DataBit.AutoSize = true;
            Lbl_DataBit.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_DataBit.Location = new Point(431, 123);
            Lbl_DataBit.Name = "Lbl_DataBit";
            Lbl_DataBit.Size = new Size(56, 18);
            Lbl_DataBit.TabIndex = 5;
            Lbl_DataBit.Text = "Data Bit";
            // 
            // txt_DataBit
            // 
            txt_DataBit.Dock = DockStyle.Fill;
            txt_DataBit.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_DataBit.Location = new Point(493, 120);
            txt_DataBit.Margin = new Padding(3, 6, 8, 6);
            txt_DataBit.MaxLength = 5;
            txt_DataBit.Name = "txt_DataBit";
            txt_DataBit.Size = new Size(247, 26);
            txt_DataBit.TabIndex = 4;
            txt_DataBit.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_StopBit
            // 
            Lbl_StopBit.Anchor = AnchorStyles.Right;
            Lbl_StopBit.AutoSize = true;
            Lbl_StopBit.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_StopBit.Location = new Point(71, 160);
            Lbl_StopBit.Name = "Lbl_StopBit";
            Lbl_StopBit.Size = new Size(56, 18);
            Lbl_StopBit.TabIndex = 6;
            Lbl_StopBit.Text = "Stop Bit";
            // 
            // txt_StopBit
            // 
            txt_StopBit.Dock = DockStyle.Fill;
            txt_StopBit.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_StopBit.Location = new Point(133, 157);
            txt_StopBit.Margin = new Padding(3, 6, 8, 6);
            txt_StopBit.MaxLength = 5;
            txt_StopBit.Name = "txt_StopBit";
            txt_StopBit.Size = new Size(247, 26);
            txt_StopBit.TabIndex = 5;
            txt_StopBit.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_TCPHeader
            // 
            Lbl_TCPHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_TCPHeader, 6);
            Lbl_TCPHeader.Dock = DockStyle.Fill;
            Lbl_TCPHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_TCPHeader.ForeColor = Color.White;
            Lbl_TCPHeader.Location = new Point(10, 194);
            Lbl_TCPHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_TCPHeader.Name = "Lbl_TCPHeader";
            Lbl_TCPHeader.Size = new Size(780, 22);
            Lbl_TCPHeader.TabIndex = 7;
            Lbl_TCPHeader.Text = "TCP";
            Lbl_TCPHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_ServerIP
            // 
            Lbl_ServerIP.Anchor = AnchorStyles.Right;
            Lbl_ServerIP.AutoSize = true;
            Lbl_ServerIP.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ServerIP.Location = new Point(62, 227);
            Lbl_ServerIP.Name = "Lbl_ServerIP";
            Lbl_ServerIP.Size = new Size(65, 18);
            Lbl_ServerIP.TabIndex = 8;
            Lbl_ServerIP.Text = "Server IP";
            // 
            // txt_ServerIP
            // 
            txt_ServerIP.Dock = DockStyle.Fill;
            txt_ServerIP.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_ServerIP.Location = new Point(133, 224);
            txt_ServerIP.Margin = new Padding(3, 6, 8, 6);
            txt_ServerIP.MaxLength = 32;
            txt_ServerIP.Name = "txt_ServerIP";
            txt_ServerIP.Size = new Size(247, 26);
            txt_ServerIP.TabIndex = 6;
            txt_ServerIP.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_PortNo
            // 
            Lbl_PortNo.Anchor = AnchorStyles.Right;
            Lbl_PortNo.AutoSize = true;
            Lbl_PortNo.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PortNo.Location = new Point(432, 227);
            Lbl_PortNo.Name = "Lbl_PortNo";
            Lbl_PortNo.Size = new Size(55, 18);
            Lbl_PortNo.TabIndex = 9;
            Lbl_PortNo.Text = "Port No";
            // 
            // txt_PortNo
            // 
            txt_PortNo.Dock = DockStyle.Fill;
            txt_PortNo.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_PortNo.Location = new Point(493, 224);
            txt_PortNo.Margin = new Padding(3, 6, 8, 6);
            txt_PortNo.MaxLength = 10;
            txt_PortNo.Name = "txt_PortNo";
            txt_PortNo.Size = new Size(247, 26);
            txt_PortNo.TabIndex = 7;
            txt_PortNo.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ClientServerHeader
            // 
            Lbl_ClientServerHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_ClientServerHeader, 6);
            Lbl_ClientServerHeader.Dock = DockStyle.Fill;
            Lbl_ClientServerHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ClientServerHeader.ForeColor = Color.White;
            Lbl_ClientServerHeader.Location = new Point(10, 261);
            Lbl_ClientServerHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_ClientServerHeader.Name = "Lbl_ClientServerHeader";
            Lbl_ClientServerHeader.Size = new Size(780, 22);
            Lbl_ClientServerHeader.TabIndex = 10;
            Lbl_ClientServerHeader.Text = "  Client / Server";
            Lbl_ClientServerHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_ClientServer
            // 
            Lbl_ClientServer.Anchor = AnchorStyles.Right;
            Lbl_ClientServer.AutoSize = true;
            Lbl_ClientServer.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ClientServer.Location = new Point(82, 301);
            Lbl_ClientServer.Name = "Lbl_ClientServer";
            Lbl_ClientServer.Size = new Size(45, 18);
            Lbl_ClientServer.TabIndex = 11;
            Lbl_ClientServer.Text = "Mode";
            // 
            // panel_ClientServer
            // 
            panel_ClientServer.Controls.Add(chk_Client);
            panel_ClientServer.Controls.Add(chk_Server);
            panel_ClientServer.Dock = DockStyle.Fill;
            panel_ClientServer.Location = new Point(133, 291);
            panel_ClientServer.Margin = new Padding(3, 6, 8, 6);
            panel_ClientServer.Name = "panel_ClientServer";
            panel_ClientServer.Size = new Size(247, 38);
            panel_ClientServer.TabIndex = 0;
            // 
            // chk_Client
            // 
            chk_Client.AutoSize = true;
            chk_Client.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            chk_Client.Location = new Point(4, 10);
            chk_Client.Margin = new Padding(4, 5, 4, 5);
            chk_Client.Name = "chk_Client";
            chk_Client.Size = new Size(64, 22);
            chk_Client.TabIndex = 0;
            chk_Client.Text = "Client";
            chk_Client.UseVisualStyleBackColor = true;
            chk_Client.CheckedChanged += chk_Client_CheckedChanged;
            // 
            // chk_Server
            // 
            chk_Server.AutoSize = true;
            chk_Server.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            chk_Server.Location = new Point(90, 10);
            chk_Server.Margin = new Padding(4, 5, 4, 5);
            chk_Server.Name = "chk_Server";
            chk_Server.Size = new Size(67, 22);
            chk_Server.TabIndex = 1;
            chk_Server.Text = "Server";
            chk_Server.UseVisualStyleBackColor = true;
            chk_Server.CheckedChanged += chk_Server_CheckedChanged;
            //
            // Lbl_PlcHeader
            //
            Lbl_PlcHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_PlcHeader, 6);
            Lbl_PlcHeader.Dock = DockStyle.Fill;
            Lbl_PlcHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcHeader.ForeColor = Color.White;
            Lbl_PlcHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_PlcHeader.Name = "Lbl_PlcHeader";
            Lbl_PlcHeader.Size = new Size(780, 22);
            Lbl_PlcHeader.TabIndex = 40;
            Lbl_PlcHeader.Text = "PLC Configuration";
            Lbl_PlcHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Lbl_Interval
            //
            Lbl_Interval.Anchor = AnchorStyles.Right;
            Lbl_Interval.AutoSize = true;
            Lbl_Interval.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Interval.Name = "Lbl_Interval";
            Lbl_Interval.TabIndex = 41;
            Lbl_Interval.Text = "Interval (ms)";
            //
            // txt_Interval
            //
            txt_Interval.Dock = DockStyle.Fill;
            txt_Interval.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Interval.Margin = new Padding(3, 6, 8, 6);
            txt_Interval.MaxLength = 6;
            txt_Interval.Name = "txt_Interval";
            txt_Interval.TabIndex = 42;
            txt_Interval.TextChanged += PlcField_TextChanged;
            //
            // Lbl_PlcCount
            //
            Lbl_PlcCount.Anchor = AnchorStyles.Right;
            Lbl_PlcCount.AutoSize = true;
            Lbl_PlcCount.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcCount.Name = "Lbl_PlcCount";
            Lbl_PlcCount.TabIndex = 43;
            Lbl_PlcCount.Text = "PLC Count";
            //
            // cmb_PlcCount
            //
            cmb_PlcCount.Dock = DockStyle.Fill;
            cmb_PlcCount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_PlcCount.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_PlcCount.Margin = new Padding(3, 6, 8, 6);
            cmb_PlcCount.Name = "cmb_PlcCount";
            cmb_PlcCount.TabIndex = 44;
            cmb_PlcCount.SelectedIndexChanged += cmb_PlcCount_SelectedIndexChanged;
            //
            // plcGrid
            //
            tableLayoutPanel1.SetColumnSpan(plcGrid, 6);
            plcGrid.ColumnCount = 6;
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30F));
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49F));
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            plcGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            plcGrid.Controls.Add(led_Plc1, 0, 1);
            plcGrid.Controls.Add(led_Plc2, 0, 2);
            plcGrid.Controls.Add(led_Plc3, 0, 3);
            plcGrid.Controls.Add(led_Plc4, 0, 4);
            plcGrid.Controls.Add(Lbl_PlcColSlaveId, 2, 0);
            plcGrid.Controls.Add(Lbl_PlcColFnCode, 3, 0);
            plcGrid.Controls.Add(Lbl_PlcColStart, 4, 0);
            plcGrid.Controls.Add(Lbl_PlcColRegisters, 5, 0);
            plcGrid.Controls.Add(Lbl_Plc1, 1, 1);
            plcGrid.Controls.Add(txt_Plc1_SlaveId, 2, 1);
            plcGrid.Controls.Add(cmb_Plc1_FnCode, 3, 1);
            plcGrid.Controls.Add(txt_Plc1_Start, 4, 1);
            plcGrid.Controls.Add(txt_Plc1_Registers, 5, 1);
            plcGrid.Controls.Add(Lbl_Plc2, 1, 2);
            plcGrid.Controls.Add(txt_Plc2_SlaveId, 2, 2);
            plcGrid.Controls.Add(cmb_Plc2_FnCode, 3, 2);
            plcGrid.Controls.Add(txt_Plc2_Start, 4, 2);
            plcGrid.Controls.Add(txt_Plc2_Registers, 5, 2);
            plcGrid.Controls.Add(Lbl_Plc3, 1, 3);
            plcGrid.Controls.Add(txt_Plc3_SlaveId, 2, 3);
            plcGrid.Controls.Add(cmb_Plc3_FnCode, 3, 3);
            plcGrid.Controls.Add(txt_Plc3_Start, 4, 3);
            plcGrid.Controls.Add(txt_Plc3_Registers, 5, 3);
            plcGrid.Controls.Add(Lbl_Plc4, 1, 4);
            plcGrid.Controls.Add(txt_Plc4_SlaveId, 2, 4);
            plcGrid.Controls.Add(cmb_Plc4_FnCode, 3, 4);
            plcGrid.Controls.Add(txt_Plc4_Start, 4, 4);
            plcGrid.Controls.Add(txt_Plc4_Registers, 5, 4);
            plcGrid.Dock = DockStyle.Fill;
            plcGrid.Margin = new Padding(0, 2, 0, 2);
            plcGrid.Name = "plcGrid";
            plcGrid.RowCount = 5;
            plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            plcGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            plcGrid.Size = new Size(780, 170);
            plcGrid.TabIndex = 45;
            //
            // Lbl_PlcColSlaveId
            //
            Lbl_PlcColSlaveId.Anchor = AnchorStyles.None;
            Lbl_PlcColSlaveId.AutoSize = true;
            Lbl_PlcColSlaveId.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcColSlaveId.Name = "Lbl_PlcColSlaveId";
            Lbl_PlcColSlaveId.TabIndex = 46;
            Lbl_PlcColSlaveId.Text = "Slave ID";
            //
            // Lbl_PlcColFnCode
            //
            Lbl_PlcColFnCode.Anchor = AnchorStyles.None;
            Lbl_PlcColFnCode.AutoSize = true;
            Lbl_PlcColFnCode.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcColFnCode.Name = "Lbl_PlcColFnCode";
            Lbl_PlcColFnCode.TabIndex = 47;
            Lbl_PlcColFnCode.Text = "Function Code";
            //
            // Lbl_PlcColStart
            //
            Lbl_PlcColStart.Anchor = AnchorStyles.None;
            Lbl_PlcColStart.AutoSize = true;
            Lbl_PlcColStart.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcColStart.Name = "Lbl_PlcColStart";
            Lbl_PlcColStart.TabIndex = 48;
            Lbl_PlcColStart.Text = "Start Address";
            //
            // Lbl_PlcColRegisters
            //
            Lbl_PlcColRegisters.Anchor = AnchorStyles.None;
            Lbl_PlcColRegisters.AutoSize = true;
            Lbl_PlcColRegisters.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcColRegisters.Name = "Lbl_PlcColRegisters";
            Lbl_PlcColRegisters.TabIndex = 49;
            Lbl_PlcColRegisters.Text = "Registers";
            //
            // Lbl_Plc1
            //
            Lbl_Plc1.Anchor = AnchorStyles.Right;
            Lbl_Plc1.AutoSize = true;
            Lbl_Plc1.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Plc1.Name = "Lbl_Plc1";
            Lbl_Plc1.TabIndex = 50;
            Lbl_Plc1.Text = "PLC 1";
            //
            // txt_Plc1_SlaveId
            //
            txt_Plc1_SlaveId.Dock = DockStyle.Fill;
            txt_Plc1_SlaveId.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc1_SlaveId.Margin = new Padding(3, 6, 8, 6);
            txt_Plc1_SlaveId.MaxLength = 3;
            txt_Plc1_SlaveId.Name = "txt_Plc1_SlaveId";
            txt_Plc1_SlaveId.TabIndex = 51;
            txt_Plc1_SlaveId.TextChanged += PlcField_TextChanged;
            //
            // cmb_Plc1_FnCode
            //
            cmb_Plc1_FnCode.Dock = DockStyle.Fill;
            cmb_Plc1_FnCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Plc1_FnCode.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_Plc1_FnCode.Margin = new Padding(3, 6, 8, 6);
            cmb_Plc1_FnCode.Name = "cmb_Plc1_FnCode";
            cmb_Plc1_FnCode.TabIndex = 52;
            cmb_Plc1_FnCode.SelectedIndexChanged += PlcField_Changed;
            //
            // txt_Plc1_Start
            //
            txt_Plc1_Start.Dock = DockStyle.Fill;
            txt_Plc1_Start.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc1_Start.Margin = new Padding(3, 6, 8, 6);
            txt_Plc1_Start.MaxLength = 6;
            txt_Plc1_Start.Name = "txt_Plc1_Start";
            txt_Plc1_Start.TabIndex = 53;
            txt_Plc1_Start.TextChanged += PlcField_TextChanged;
            //
            // txt_Plc1_Registers
            //
            txt_Plc1_Registers.Dock = DockStyle.Fill;
            txt_Plc1_Registers.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc1_Registers.Margin = new Padding(3, 6, 8, 6);
            txt_Plc1_Registers.MaxLength = 4;
            txt_Plc1_Registers.Name = "txt_Plc1_Registers";
            txt_Plc1_Registers.TabIndex = 54;
            txt_Plc1_Registers.TextChanged += PlcField_TextChanged;
            //
            // Lbl_Plc2
            //
            Lbl_Plc2.Anchor = AnchorStyles.Right;
            Lbl_Plc2.AutoSize = true;
            Lbl_Plc2.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Plc2.Name = "Lbl_Plc2";
            Lbl_Plc2.TabIndex = 55;
            Lbl_Plc2.Text = "PLC 2";
            //
            // txt_Plc2_SlaveId
            //
            txt_Plc2_SlaveId.Dock = DockStyle.Fill;
            txt_Plc2_SlaveId.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc2_SlaveId.Margin = new Padding(3, 6, 8, 6);
            txt_Plc2_SlaveId.MaxLength = 3;
            txt_Plc2_SlaveId.Name = "txt_Plc2_SlaveId";
            txt_Plc2_SlaveId.TabIndex = 56;
            txt_Plc2_SlaveId.TextChanged += PlcField_TextChanged;
            //
            // cmb_Plc2_FnCode
            //
            cmb_Plc2_FnCode.Dock = DockStyle.Fill;
            cmb_Plc2_FnCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Plc2_FnCode.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_Plc2_FnCode.Margin = new Padding(3, 6, 8, 6);
            cmb_Plc2_FnCode.Name = "cmb_Plc2_FnCode";
            cmb_Plc2_FnCode.TabIndex = 57;
            cmb_Plc2_FnCode.SelectedIndexChanged += PlcField_Changed;
            //
            // txt_Plc2_Start
            //
            txt_Plc2_Start.Dock = DockStyle.Fill;
            txt_Plc2_Start.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc2_Start.Margin = new Padding(3, 6, 8, 6);
            txt_Plc2_Start.MaxLength = 6;
            txt_Plc2_Start.Name = "txt_Plc2_Start";
            txt_Plc2_Start.TabIndex = 58;
            txt_Plc2_Start.TextChanged += PlcField_TextChanged;
            //
            // txt_Plc2_Registers
            //
            txt_Plc2_Registers.Dock = DockStyle.Fill;
            txt_Plc2_Registers.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc2_Registers.Margin = new Padding(3, 6, 8, 6);
            txt_Plc2_Registers.MaxLength = 4;
            txt_Plc2_Registers.Name = "txt_Plc2_Registers";
            txt_Plc2_Registers.TabIndex = 59;
            txt_Plc2_Registers.TextChanged += PlcField_TextChanged;
            //
            // Lbl_Plc3
            //
            Lbl_Plc3.Anchor = AnchorStyles.Right;
            Lbl_Plc3.AutoSize = true;
            Lbl_Plc3.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Plc3.Name = "Lbl_Plc3";
            Lbl_Plc3.TabIndex = 60;
            Lbl_Plc3.Text = "PLC 3";
            //
            // txt_Plc3_SlaveId
            //
            txt_Plc3_SlaveId.Dock = DockStyle.Fill;
            txt_Plc3_SlaveId.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc3_SlaveId.Margin = new Padding(3, 6, 8, 6);
            txt_Plc3_SlaveId.MaxLength = 3;
            txt_Plc3_SlaveId.Name = "txt_Plc3_SlaveId";
            txt_Plc3_SlaveId.TabIndex = 61;
            txt_Plc3_SlaveId.TextChanged += PlcField_TextChanged;
            //
            // cmb_Plc3_FnCode
            //
            cmb_Plc3_FnCode.Dock = DockStyle.Fill;
            cmb_Plc3_FnCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Plc3_FnCode.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_Plc3_FnCode.Margin = new Padding(3, 6, 8, 6);
            cmb_Plc3_FnCode.Name = "cmb_Plc3_FnCode";
            cmb_Plc3_FnCode.TabIndex = 62;
            cmb_Plc3_FnCode.SelectedIndexChanged += PlcField_Changed;
            //
            // txt_Plc3_Start
            //
            txt_Plc3_Start.Dock = DockStyle.Fill;
            txt_Plc3_Start.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc3_Start.Margin = new Padding(3, 6, 8, 6);
            txt_Plc3_Start.MaxLength = 6;
            txt_Plc3_Start.Name = "txt_Plc3_Start";
            txt_Plc3_Start.TabIndex = 63;
            txt_Plc3_Start.TextChanged += PlcField_TextChanged;
            //
            // txt_Plc3_Registers
            //
            txt_Plc3_Registers.Dock = DockStyle.Fill;
            txt_Plc3_Registers.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc3_Registers.Margin = new Padding(3, 6, 8, 6);
            txt_Plc3_Registers.MaxLength = 4;
            txt_Plc3_Registers.Name = "txt_Plc3_Registers";
            txt_Plc3_Registers.TabIndex = 64;
            txt_Plc3_Registers.TextChanged += PlcField_TextChanged;
            //
            // Lbl_Plc4
            //
            Lbl_Plc4.Anchor = AnchorStyles.Right;
            Lbl_Plc4.AutoSize = true;
            Lbl_Plc4.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Plc4.Name = "Lbl_Plc4";
            Lbl_Plc4.TabIndex = 65;
            Lbl_Plc4.Text = "PLC 4";
            //
            // txt_Plc4_SlaveId
            //
            txt_Plc4_SlaveId.Dock = DockStyle.Fill;
            txt_Plc4_SlaveId.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc4_SlaveId.Margin = new Padding(3, 6, 8, 6);
            txt_Plc4_SlaveId.MaxLength = 3;
            txt_Plc4_SlaveId.Name = "txt_Plc4_SlaveId";
            txt_Plc4_SlaveId.TabIndex = 66;
            txt_Plc4_SlaveId.TextChanged += PlcField_TextChanged;
            //
            // cmb_Plc4_FnCode
            //
            cmb_Plc4_FnCode.Dock = DockStyle.Fill;
            cmb_Plc4_FnCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Plc4_FnCode.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_Plc4_FnCode.Margin = new Padding(3, 6, 8, 6);
            cmb_Plc4_FnCode.Name = "cmb_Plc4_FnCode";
            cmb_Plc4_FnCode.TabIndex = 67;
            cmb_Plc4_FnCode.SelectedIndexChanged += PlcField_Changed;
            //
            // txt_Plc4_Start
            //
            txt_Plc4_Start.Dock = DockStyle.Fill;
            txt_Plc4_Start.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc4_Start.Margin = new Padding(3, 6, 8, 6);
            txt_Plc4_Start.MaxLength = 6;
            txt_Plc4_Start.Name = "txt_Plc4_Start";
            txt_Plc4_Start.TabIndex = 68;
            txt_Plc4_Start.TextChanged += PlcField_TextChanged;
            //
            // txt_Plc4_Registers
            //
            txt_Plc4_Registers.Dock = DockStyle.Fill;
            txt_Plc4_Registers.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Plc4_Registers.Margin = new Padding(3, 6, 8, 6);
            txt_Plc4_Registers.MaxLength = 4;
            txt_Plc4_Registers.Name = "txt_Plc4_Registers";
            txt_Plc4_Registers.TabIndex = 69;
            txt_Plc4_Registers.TextChanged += PlcField_TextChanged;
            //
            // Lbl_PlcTotal
            //
            tableLayoutPanel1.SetColumnSpan(plcTotalPanel, 6);
            plcTotalPanel.Controls.Add(Lbl_PlcTotalValue);
            plcTotalPanel.Controls.Add(Lbl_PlcTotal);
            plcTotalPanel.Controls.Add(Lbl_PlcWarning);
            plcTotalPanel.Dock = DockStyle.Fill;
            plcTotalPanel.FlowDirection = FlowDirection.RightToLeft;
            plcTotalPanel.Margin = new Padding(0, 0, 8, 2);
            plcTotalPanel.Name = "plcTotalPanel";
            plcTotalPanel.Size = new Size(780, 22);
            plcTotalPanel.TabIndex = 70;
            // 
            // Lbl_PlcTotalValue
            // 
            Lbl_PlcTotalValue.Anchor = AnchorStyles.None;
            Lbl_PlcTotalValue.AutoSize = true;
            Lbl_PlcTotalValue.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcTotalValue.Margin = new Padding(2, 3, 0, 0);
            Lbl_PlcTotalValue.Name = "Lbl_PlcTotalValue";
            Lbl_PlcTotalValue.TabIndex = 71;
            Lbl_PlcTotalValue.Text = "0 / 100";
            // 
            // Lbl_PlcTotal
            // 
            Lbl_PlcTotal.Anchor = AnchorStyles.None;
            Lbl_PlcTotal.AutoSize = true;
            Lbl_PlcTotal.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Lbl_PlcTotal.Margin = new Padding(0, 3, 2, 0);
            Lbl_PlcTotal.Name = "Lbl_PlcTotal";
            Lbl_PlcTotal.TabIndex = 72;
            Lbl_PlcTotal.Text = "Total Registers Count =";
            // 
            // Lbl_PlcWarning
            // 
            Lbl_PlcWarning.Anchor = AnchorStyles.None;
            Lbl_PlcWarning.AutoSize = true;
            Lbl_PlcWarning.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_PlcWarning.ForeColor = Color.Red;
            Lbl_PlcWarning.Margin = new Padding(0, 3, 24, 0);
            Lbl_PlcWarning.Name = "Lbl_PlcWarning";
            Lbl_PlcWarning.TabIndex = 73;
            Lbl_PlcWarning.Text = "Number of Registers is More than 100";
            Lbl_PlcWarning.Visible = false;
            // 
            // led_Plc1
            // 
            led_Plc1.Anchor = AnchorStyles.None;
            led_Plc1.BackColor = Color.Gray;
            led_Plc1.Margin = new Padding(3, 3, 3, 3);
            led_Plc1.Name = "led_Plc1";
            led_Plc1.Size = new Size(14, 14);
            led_Plc1.TabIndex = 81;
            // 
            // led_Plc2
            // 
            led_Plc2.Anchor = AnchorStyles.None;
            led_Plc2.BackColor = Color.Gray;
            led_Plc2.Margin = new Padding(3, 3, 3, 3);
            led_Plc2.Name = "led_Plc2";
            led_Plc2.Size = new Size(14, 14);
            led_Plc2.TabIndex = 82;
            // 
            // led_Plc3
            // 
            led_Plc3.Anchor = AnchorStyles.None;
            led_Plc3.BackColor = Color.Gray;
            led_Plc3.Margin = new Padding(3, 3, 3, 3);
            led_Plc3.Name = "led_Plc3";
            led_Plc3.Size = new Size(14, 14);
            led_Plc3.TabIndex = 83;
            // 
            // led_Plc4
            // 
            led_Plc4.Anchor = AnchorStyles.None;
            led_Plc4.BackColor = Color.Gray;
            led_Plc4.Margin = new Padding(3, 3, 3, 3);
            led_Plc4.Name = "led_Plc4";
            led_Plc4.Size = new Size(14, 14);
            led_Plc4.TabIndex = 84;
            // 
            // ModbusConfig
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "ModbusConfig";
            Size = new Size(800, 624);
            Load += ModbusConfigControl_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            plcGrid.ResumeLayout(false);
            plcGrid.PerformLayout();
            panel_ClientServer.ResumeLayout(false);
            panel_ClientServer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        // Section headers (SteelBlue banners)
        private Label Lbl_RTUHeader;
        private Label Lbl_TCPHeader;
        private Label Lbl_ClientServerHeader;

        // Protocol selector
        private Label Lbl_Protocol;
        private ComboBox cmb_Protocol;

        // RTU parameters
        private Label Lbl_SlaveID; 
        private TextBox txt_SlaveID;
        private Label Lbl_Parity; 
        private TextBox txt_Parity;
        private Label Lbl_BaudRate;
        private TextBox txt_BaudRate;
        private Label Lbl_DataBit;
        private TextBox txt_DataBit;
        private Label Lbl_StopBit;
        private TextBox txt_StopBit;

        // TCP parameters
        private Label Lbl_ServerIP;
        private TextBox txt_ServerIP;
        private Label Lbl_PortNo; 
        private TextBox txt_PortNo;

        // Client / Server
        private Label Lbl_ClientServer;
        private Panel panel_ClientServer;
        private CheckBox chk_Client;
        private CheckBox chk_Server;

        // PLC configuration
        private Label Lbl_PlcHeader;
        private Label Lbl_Interval;
        private TextBox txt_Interval;
        private Label Lbl_PlcCount;
        private ComboBox cmb_PlcCount;
        private TableLayoutPanel plcGrid;
        private Label Lbl_PlcColSlaveId;
        private Label Lbl_PlcColFnCode;
        private Label Lbl_PlcColStart;
        private Label Lbl_PlcColRegisters;
        private Label Lbl_PlcTotal;
        private Label Lbl_PlcTotalValue;
        private Label Lbl_PlcWarning;
        private Panel led_Plc1;
        private Panel led_Plc2;
        private Panel led_Plc3;
        private Panel led_Plc4;
        private FlowLayoutPanel plcTotalPanel;
        private Label Lbl_Plc1;
        private TextBox txt_Plc1_SlaveId;
        private ComboBox cmb_Plc1_FnCode;
        private TextBox txt_Plc1_Start;
        private TextBox txt_Plc1_Registers;
        private Label Lbl_Plc2;
        private TextBox txt_Plc2_SlaveId;
        private ComboBox cmb_Plc2_FnCode;
        private TextBox txt_Plc2_Start;
        private TextBox txt_Plc2_Registers;
        private Label Lbl_Plc3;
        private TextBox txt_Plc3_SlaveId;
        private ComboBox cmb_Plc3_FnCode;
        private TextBox txt_Plc3_Start;
        private TextBox txt_Plc3_Registers;
        private Label Lbl_Plc4;
        private TextBox txt_Plc4_SlaveId;
        private ComboBox cmb_Plc4_FnCode;
        private TextBox txt_Plc4_Start;
        private TextBox txt_Plc4_Registers;
    }
}