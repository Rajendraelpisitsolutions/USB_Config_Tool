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
            Lbl_PlcTotal = new Label();
            Lbl_PlcTotalValue = new Label();
            Lbl_PlcWarning = new Label();
            plcTotalPanel = new FlowLayoutPanel();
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
            plcGrid.Dock = DockStyle.Fill;
            plcGrid.Margin = new Padding(0, 2, 0, 2);
            plcGrid.Name = "plcGrid";
            plcGrid.Size = new Size(780, 170);
            plcGrid.TabIndex = 45;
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
        private Label Lbl_PlcTotal;
        private Label Lbl_PlcTotalValue;
        private Label Lbl_PlcWarning;
        private FlowLayoutPanel plcTotalPanel;
    }
}