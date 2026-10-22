using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    partial class NetworkConfigControl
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
            Lbl_GeneralHeader = new Label();
            Lbl_Protocol = new Label();
            cmbProtocol = new ComboBox();
            Lbl_TCPHeader = new Label();
            Lbl_ServerIP = new Label();
            edit_ServerIP = new TextBox();
            Lbl_ServerPort = new Label();
            edit_ServerPort = new TextBox();
            Lbl_MQTTHeader = new Label();
            Lbl_Username = new Label();
            edit_Username = new TextBox();
            Lbl_Password = new Label();
            edit_Password = new TextBox();
            Lbl_MQTTServerIP = new Label();
            edit_MQTTServerIP = new TextBox();
            Lbl_MQTTPort = new Label();
            edit_MQTTPort = new TextBox();
            Lbl_TopicName = new Label();
            edit_TopicName = new TextBox();
            Lbl_WifiHeader = new Label();
            Lbl_WifiUsername = new Label();
            edit_WifiUsername = new TextBox();
            Lbl_WifiPassword = new Label();
            edit_WifiPassword = new TextBox();
            Lbl_SatcomHeader = new Label();
            Lbl_SatcomPostTime = new Label();
            edit_SatcomPostTime = new TextBox();
            Lbl_SatcomMinSigStr = new Label();
            edit_SatcomMinSigStr = new TextBox();
            Lbl_FourGPost = new Label();
            edit_FourGPost = new TextBox();
            Lbl_FourGMinStr = new Label();
            edit_FourGMinStr = new TextBox();
            Lbl_SetOffSetValue = new Label();
            edit_SetOffSetValue = new TextBox();
            Lbl_MiscHeader = new Label();
            Lbl_ElpisServer = new Label();
            edit_ElpisServer = new CheckBox();
            Lbl_extServer = new Label();
            edit_extServer = new CheckBox();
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
            tableLayoutPanel1.Controls.Add(Lbl_GeneralHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_Protocol, 0, 1);
            tableLayoutPanel1.Controls.Add(cmbProtocol, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_TCPHeader, 0, 2);
            tableLayoutPanel1.Controls.Add(Lbl_ServerIP, 0, 3);
            tableLayoutPanel1.Controls.Add(edit_ServerIP, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_ServerPort, 3, 3);
            tableLayoutPanel1.Controls.Add(edit_ServerPort, 4, 3);
            tableLayoutPanel1.Controls.Add(Lbl_MQTTHeader, 0, 4);
            tableLayoutPanel1.Controls.Add(Lbl_Username, 0, 5);
            tableLayoutPanel1.Controls.Add(edit_Username, 1, 5);
            tableLayoutPanel1.Controls.Add(Lbl_Password, 3, 5);
            tableLayoutPanel1.Controls.Add(edit_Password, 4, 5);
            tableLayoutPanel1.Controls.Add(Lbl_MQTTServerIP, 0, 6);
            tableLayoutPanel1.Controls.Add(edit_MQTTServerIP, 1, 6);
            tableLayoutPanel1.Controls.Add(Lbl_MQTTPort, 3, 6);
            tableLayoutPanel1.Controls.Add(edit_MQTTPort, 4, 6);
            tableLayoutPanel1.Controls.Add(Lbl_TopicName, 0, 7);
            tableLayoutPanel1.Controls.Add(edit_TopicName, 1, 7);
            tableLayoutPanel1.Controls.Add(Lbl_WifiHeader, 0, 8);
            tableLayoutPanel1.Controls.Add(Lbl_WifiUsername, 0, 9);
            tableLayoutPanel1.Controls.Add(edit_WifiUsername, 1, 9);
            tableLayoutPanel1.Controls.Add(Lbl_WifiPassword, 3, 9);
            tableLayoutPanel1.Controls.Add(edit_WifiPassword, 4, 9);
            tableLayoutPanel1.Controls.Add(Lbl_SatcomHeader, 0, 10);
            tableLayoutPanel1.Controls.Add(Lbl_SatcomPostTime, 0, 11);
            tableLayoutPanel1.Controls.Add(edit_SatcomPostTime, 1, 11);
            tableLayoutPanel1.Controls.Add(Lbl_SatcomMinSigStr, 3, 11);
            tableLayoutPanel1.Controls.Add(edit_SatcomMinSigStr, 4, 11);
            tableLayoutPanel1.Controls.Add(Lbl_FourGPost, 0, 12);
            tableLayoutPanel1.Controls.Add(edit_FourGPost, 1, 12);
            tableLayoutPanel1.Controls.Add(Lbl_FourGMinStr, 3, 12);
            tableLayoutPanel1.Controls.Add(edit_FourGMinStr, 4, 12);
            tableLayoutPanel1.Controls.Add(Lbl_SetOffSetValue, 0, 13);
            tableLayoutPanel1.Controls.Add(edit_SetOffSetValue, 1, 13);
            tableLayoutPanel1.Controls.Add(Lbl_MiscHeader, 0, 14);
            tableLayoutPanel1.Controls.Add(Lbl_ElpisServer, 0, 15);
            tableLayoutPanel1.Controls.Add(edit_ElpisServer, 1, 15);
            tableLayoutPanel1.Controls.Add(Lbl_extServer, 3, 15);
            tableLayoutPanel1.Controls.Add(edit_extServer, 4, 15);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 16;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.Size = new Size(800, 596);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_GeneralHeader
            // 
            Lbl_GeneralHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_GeneralHeader, 6);
            Lbl_GeneralHeader.Dock = DockStyle.Fill;
            Lbl_GeneralHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_GeneralHeader.ForeColor = Color.White;
            Lbl_GeneralHeader.Location = new Point(10, 16);
            Lbl_GeneralHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_GeneralHeader.Name = "Lbl_GeneralHeader";
            Lbl_GeneralHeader.Size = new Size(780, 22);
            Lbl_GeneralHeader.TabIndex = 0;
            Lbl_GeneralHeader.Text = "General";
            Lbl_GeneralHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_Protocol
            // 
            Lbl_Protocol.Anchor = AnchorStyles.Right;
            Lbl_Protocol.AutoSize = true;
            Lbl_Protocol.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Protocol.Location = new Point(13, 49);
            Lbl_Protocol.Name = "Lbl_Protocol";
            Lbl_Protocol.Size = new Size(121, 18);
            Lbl_Protocol.TabIndex = 10;
            Lbl_Protocol.Text = "NW Protocol";
            // 
            // cmbProtocol
            // 
            cmbProtocol.Dock = DockStyle.Fill;
            cmbProtocol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProtocol.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmbProtocol.Location = new Point(140, 46);
            cmbProtocol.Margin = new Padding(3, 6, 8, 6);
            cmbProtocol.Name = "cmbProtocol";
            cmbProtocol.Size = new Size(210, 26);
            cmbProtocol.TabIndex = 100;
            cmbProtocol.SelectedIndexChanged += CmbProtocol_SelectedIndexChanged;
            // 
            // Lbl_TCPHeader
            // 
            Lbl_TCPHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_TCPHeader, 6);
            Lbl_TCPHeader.Dock = DockStyle.Fill;
            Lbl_TCPHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_TCPHeader.ForeColor = Color.White;
            Lbl_TCPHeader.Location = new Point(10, 83);
            Lbl_TCPHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_TCPHeader.Name = "Lbl_TCPHeader";
            Lbl_TCPHeader.Size = new Size(780, 22);
            Lbl_TCPHeader.TabIndex = 1;
            Lbl_TCPHeader.Text = "TCP";
            Lbl_TCPHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_ServerIP
            // 
            Lbl_ServerIP.Anchor = AnchorStyles.Right;
            Lbl_ServerIP.AutoSize = true;
            Lbl_ServerIP.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ServerIP.Location = new Point(71, 116);
            Lbl_ServerIP.Name = "Lbl_ServerIP";
            Lbl_ServerIP.Size = new Size(63, 18);
            Lbl_ServerIP.TabIndex = 20;
            Lbl_ServerIP.Text = "Server IP";
            // 
            // edit_ServerIP
            // 
            edit_ServerIP.Dock = DockStyle.Fill;
            edit_ServerIP.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ServerIP.Location = new Point(140, 113);
            edit_ServerIP.Margin = new Padding(3, 6, 8, 6);
            edit_ServerIP.MaxLength = 50;
            edit_ServerIP.Name = "edit_ServerIP";
            edit_ServerIP.Size = new Size(210, 26);
            edit_ServerIP.TabIndex = 110;
            edit_ServerIP.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ServerPort
            // 
            Lbl_ServerPort.Anchor = AnchorStyles.Right;
            Lbl_ServerPort.AutoSize = true;
            Lbl_ServerPort.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ServerPort.Location = new Point(437, 116);
            Lbl_ServerPort.Name = "Lbl_ServerPort";
            Lbl_ServerPort.Size = new Size(77, 18);
            Lbl_ServerPort.TabIndex = 21;
            Lbl_ServerPort.Text = "Server Port";
            // 
            // edit_ServerPort
            // 
            edit_ServerPort.Dock = DockStyle.Fill;
            edit_ServerPort.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ServerPort.Location = new Point(520, 113);
            edit_ServerPort.Margin = new Padding(3, 6, 8, 6);
            edit_ServerPort.MaxLength = 10;
            edit_ServerPort.Name = "edit_ServerPort";
            edit_ServerPort.Size = new Size(210, 26);
            edit_ServerPort.TabIndex = 111;
            edit_ServerPort.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_MQTTHeader
            // 
            Lbl_MQTTHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_MQTTHeader, 6);
            Lbl_MQTTHeader.Dock = DockStyle.Fill;
            Lbl_MQTTHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_MQTTHeader.ForeColor = Color.White;
            Lbl_MQTTHeader.Location = new Point(10, 150);
            Lbl_MQTTHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_MQTTHeader.Name = "Lbl_MQTTHeader";
            Lbl_MQTTHeader.Size = new Size(780, 22);
            Lbl_MQTTHeader.TabIndex = 2;
            Lbl_MQTTHeader.Text = "MQTT";
            Lbl_MQTTHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_Username
            // 
            Lbl_Username.Anchor = AnchorStyles.Right;
            Lbl_Username.AutoSize = true;
            Lbl_Username.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Username.Location = new Point(62, 183);
            Lbl_Username.Name = "Lbl_Username";
            Lbl_Username.Size = new Size(72, 18);
            Lbl_Username.TabIndex = 30;
            Lbl_Username.Text = "Username";
            // 
            // edit_Username
            // 
            edit_Username.Dock = DockStyle.Fill;
            edit_Username.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Username.Location = new Point(140, 180);
            edit_Username.Margin = new Padding(3, 6, 8, 6);
            edit_Username.MaxLength = 50;
            edit_Username.Name = "edit_Username";
            edit_Username.Size = new Size(210, 26);
            edit_Username.TabIndex = 120;
            edit_Username.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_Password
            // 
            Lbl_Password.Anchor = AnchorStyles.Right;
            Lbl_Password.AutoSize = true;
            Lbl_Password.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Password.Location = new Point(447, 183);
            Lbl_Password.Name = "Lbl_Password";
            Lbl_Password.Size = new Size(67, 18);
            Lbl_Password.TabIndex = 31;
            Lbl_Password.Text = "Password";
            // 
            // edit_Password
            // 
            edit_Password.Dock = DockStyle.Fill;
            edit_Password.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Password.Location = new Point(520, 180);
            edit_Password.Margin = new Padding(3, 6, 8, 6);
            edit_Password.MaxLength = 50;
            edit_Password.Name = "edit_Password";
            edit_Password.Size = new Size(210, 26);
            edit_Password.TabIndex = 121;
            edit_Password.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_MQTTServerIP
            // 
            Lbl_MQTTServerIP.Anchor = AnchorStyles.Right;
            Lbl_MQTTServerIP.AutoSize = true;
            Lbl_MQTTServerIP.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_MQTTServerIP.Location = new Point(35, 220);
            Lbl_MQTTServerIP.Name = "Lbl_MQTTServerIP";
            Lbl_MQTTServerIP.Size = new Size(99, 18);
            Lbl_MQTTServerIP.TabIndex = 32;
            Lbl_MQTTServerIP.Text = "Server IP / URL";
            // 
            // edit_MQTTServerIP
            // 
            edit_MQTTServerIP.Dock = DockStyle.Fill;
            edit_MQTTServerIP.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_MQTTServerIP.Location = new Point(140, 217);
            edit_MQTTServerIP.Margin = new Padding(3, 6, 8, 6);
            edit_MQTTServerIP.MaxLength = 100;
            edit_MQTTServerIP.Name = "edit_MQTTServerIP";
            edit_MQTTServerIP.Size = new Size(210, 26);
            edit_MQTTServerIP.TabIndex = 122;
            edit_MQTTServerIP.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_MQTTPort
            // 
            Lbl_MQTTPort.Anchor = AnchorStyles.Right;
            Lbl_MQTTPort.AutoSize = true;
            Lbl_MQTTPort.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_MQTTPort.Location = new Point(480, 220);
            Lbl_MQTTPort.Name = "Lbl_MQTTPort";
            Lbl_MQTTPort.Size = new Size(34, 18);
            Lbl_MQTTPort.TabIndex = 33;
            Lbl_MQTTPort.Text = "Port";
            // 
            // edit_MQTTPort
            // 
            edit_MQTTPort.Dock = DockStyle.Fill;
            edit_MQTTPort.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_MQTTPort.Location = new Point(520, 217);
            edit_MQTTPort.Margin = new Padding(3, 6, 8, 6);
            edit_MQTTPort.MaxLength = 10;
            edit_MQTTPort.Name = "edit_MQTTPort";
            edit_MQTTPort.Size = new Size(210, 26);
            edit_MQTTPort.TabIndex = 123;
            edit_MQTTPort.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_TopicName
            // 
            Lbl_TopicName.Anchor = AnchorStyles.Right;
            Lbl_TopicName.AutoSize = true;
            Lbl_TopicName.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_TopicName.Location = new Point(54, 257);
            Lbl_TopicName.Name = "Lbl_TopicName";
            Lbl_TopicName.Size = new Size(80, 18);
            Lbl_TopicName.TabIndex = 34;
            Lbl_TopicName.Text = "Topic Name";
            // 
            // edit_TopicName
            // 
            edit_TopicName.Dock = DockStyle.Fill;
            edit_TopicName.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_TopicName.Location = new Point(140, 254);
            edit_TopicName.Margin = new Padding(3, 6, 8, 6);
            edit_TopicName.MaxLength = 100;
            edit_TopicName.Name = "edit_TopicName";
            edit_TopicName.Size = new Size(210, 26);
            edit_TopicName.TabIndex = 124;
            edit_TopicName.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_WifiHeader
            // 
            Lbl_WifiHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_WifiHeader, 6);
            Lbl_WifiHeader.Dock = DockStyle.Fill;
            Lbl_WifiHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_WifiHeader.ForeColor = Color.White;
            Lbl_WifiHeader.Location = new Point(10, 291);
            Lbl_WifiHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_WifiHeader.Name = "Lbl_WifiHeader";
            Lbl_WifiHeader.Size = new Size(780, 22);
            Lbl_WifiHeader.TabIndex = 3;
            Lbl_WifiHeader.Text = "WiFi";
            Lbl_WifiHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_WifiUsername
            // 
            Lbl_WifiUsername.Anchor = AnchorStyles.Right;
            Lbl_WifiUsername.AutoSize = true;
            Lbl_WifiUsername.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_WifiUsername.Location = new Point(33, 324);
            Lbl_WifiUsername.Name = "Lbl_WifiUsername";
            Lbl_WifiUsername.Size = new Size(101, 18);
            Lbl_WifiUsername.TabIndex = 40;
            Lbl_WifiUsername.Text = "Wifi Username";
            // 
            // edit_WifiUsername
            // 
            edit_WifiUsername.Dock = DockStyle.Fill;
            edit_WifiUsername.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_WifiUsername.Location = new Point(140, 321);
            edit_WifiUsername.Margin = new Padding(3, 6, 8, 6);
            edit_WifiUsername.MaxLength = 100;
            edit_WifiUsername.Name = "edit_WifiUsername";
            edit_WifiUsername.Size = new Size(210, 26);
            edit_WifiUsername.TabIndex = 130;
            edit_WifiUsername.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_WifiPassword
            // 
            Lbl_WifiPassword.Anchor = AnchorStyles.Right;
            Lbl_WifiPassword.AutoSize = true;
            Lbl_WifiPassword.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_WifiPassword.Location = new Point(418, 324);
            Lbl_WifiPassword.Name = "Lbl_WifiPassword";
            Lbl_WifiPassword.Size = new Size(96, 18);
            Lbl_WifiPassword.TabIndex = 41;
            Lbl_WifiPassword.Text = "Wifi Password";
            // 
            // edit_WifiPassword
            // 
            edit_WifiPassword.Dock = DockStyle.Fill;
            edit_WifiPassword.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_WifiPassword.Location = new Point(520, 321);
            edit_WifiPassword.Margin = new Padding(3, 6, 8, 6);
            edit_WifiPassword.MaxLength = 100;
            edit_WifiPassword.Name = "edit_WifiPassword";
            edit_WifiPassword.Size = new Size(210, 26);
            edit_WifiPassword.TabIndex = 131;
            edit_WifiPassword.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_SatcomHeader
            // 
            Lbl_SatcomHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_SatcomHeader, 6);
            Lbl_SatcomHeader.Dock = DockStyle.Fill;
            Lbl_SatcomHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SatcomHeader.ForeColor = Color.White;
            Lbl_SatcomHeader.Location = new Point(10, 358);
            Lbl_SatcomHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_SatcomHeader.Name = "Lbl_SatcomHeader";
            Lbl_SatcomHeader.Size = new Size(780, 22);
            Lbl_SatcomHeader.TabIndex = 4;
            Lbl_SatcomHeader.Text = "Satcom";
            Lbl_SatcomHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_SatcomPostTime
            // 
            Lbl_SatcomPostTime.Anchor = AnchorStyles.Right;
            Lbl_SatcomPostTime.AutoSize = true;
            Lbl_SatcomPostTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SatcomPostTime.Location = new Point(32, 391);
            Lbl_SatcomPostTime.Name = "Lbl_SatcomPostTime";
            Lbl_SatcomPostTime.Size = new Size(102, 18);
            Lbl_SatcomPostTime.TabIndex = 50;
            Lbl_SatcomPostTime.Text = "Satcom Posting";
            // 
            // edit_SatcomPostTime
            // 
            edit_SatcomPostTime.Dock = DockStyle.Fill;
            edit_SatcomPostTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SatcomPostTime.Location = new Point(140, 388);
            edit_SatcomPostTime.Margin = new Padding(3, 6, 8, 6);
            edit_SatcomPostTime.MaxLength = 100;
            edit_SatcomPostTime.Name = "edit_SatcomPostTime";
            edit_SatcomPostTime.Size = new Size(210, 26);
            edit_SatcomPostTime.TabIndex = 140;
            edit_SatcomPostTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_SatcomMinSigStr
            // 
            Lbl_SatcomMinSigStr.Anchor = AnchorStyles.Right;
            Lbl_SatcomMinSigStr.AutoSize = true;
            Lbl_SatcomMinSigStr.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SatcomMinSigStr.Location = new Point(412, 391);
            Lbl_SatcomMinSigStr.Name = "Lbl_SatcomMinSigStr";
            Lbl_SatcomMinSigStr.Size = new Size(102, 18);
            Lbl_SatcomMinSigStr.TabIndex = 51;
            Lbl_SatcomMinSigStr.Text = "Satcom Min Sig";
            // 
            // edit_SatcomMinSigStr
            // 
            edit_SatcomMinSigStr.Dock = DockStyle.Fill;
            edit_SatcomMinSigStr.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SatcomMinSigStr.Location = new Point(520, 388);
            edit_SatcomMinSigStr.Margin = new Padding(3, 6, 8, 6);
            edit_SatcomMinSigStr.MaxLength = 100;
            edit_SatcomMinSigStr.Name = "edit_SatcomMinSigStr";
            edit_SatcomMinSigStr.Size = new Size(210, 26);
            edit_SatcomMinSigStr.TabIndex = 141;
            edit_SatcomMinSigStr.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_FourGPost
            // 
            Lbl_FourGPost.Anchor = AnchorStyles.Right;
            Lbl_FourGPost.AutoSize = true;
            Lbl_FourGPost.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_FourGPost.Location = new Point(26, 428);
            Lbl_FourGPost.Name = "Lbl_FourGPost";
            Lbl_FourGPost.Size = new Size(108, 18);
            Lbl_FourGPost.TabIndex = 52;
            Lbl_FourGPost.Text = "4G Posting Time";
            // 
            // edit_FourGPost
            // 
            edit_FourGPost.Dock = DockStyle.Fill;
            edit_FourGPost.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_FourGPost.Location = new Point(140, 425);
            edit_FourGPost.Margin = new Padding(3, 6, 8, 6);
            edit_FourGPost.MaxLength = 100;
            edit_FourGPost.Name = "edit_FourGPost";
            edit_FourGPost.Size = new Size(210, 26);
            edit_FourGPost.TabIndex = 150;
            edit_FourGPost.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_FourGMinStr
            // 
            Lbl_FourGMinStr.Anchor = AnchorStyles.Right;
            Lbl_FourGMinStr.AutoSize = true;
            Lbl_FourGMinStr.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_FourGMinStr.Location = new Point(440, 428);
            Lbl_FourGMinStr.Name = "Lbl_FourGMinStr";
            Lbl_FourGMinStr.Size = new Size(74, 18);
            Lbl_FourGMinStr.TabIndex = 53;
            Lbl_FourGMinStr.Text = "4G Min Sig";
            // 
            // edit_FourGMinStr
            // 
            edit_FourGMinStr.Dock = DockStyle.Fill;
            edit_FourGMinStr.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_FourGMinStr.Location = new Point(520, 425);
            edit_FourGMinStr.Margin = new Padding(3, 6, 8, 6);
            edit_FourGMinStr.MaxLength = 100;
            edit_FourGMinStr.Name = "edit_FourGMinStr";
            edit_FourGMinStr.Size = new Size(210, 26);
            edit_FourGMinStr.TabIndex = 151;
            edit_FourGMinStr.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_SetOffSetValue
            // 
            Lbl_SetOffSetValue.Anchor = AnchorStyles.Right;
            Lbl_SetOffSetValue.AutoSize = true;
            Lbl_SetOffSetValue.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SetOffSetValue.Location = new Point(27, 465);
            Lbl_SetOffSetValue.Name = "Lbl_SetOffSetValue";
            Lbl_SetOffSetValue.Size = new Size(107, 18);
            Lbl_SetOffSetValue.TabIndex = 54;
            Lbl_SetOffSetValue.Text = "Set Offset Value";
            // 
            // edit_SetOffSetValue
            // 
            edit_SetOffSetValue.Dock = DockStyle.Fill;
            edit_SetOffSetValue.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SetOffSetValue.Location = new Point(140, 462);
            edit_SetOffSetValue.Margin = new Padding(3, 6, 8, 6);
            edit_SetOffSetValue.MaxLength = 100;
            edit_SetOffSetValue.Name = "edit_SetOffSetValue";
            edit_SetOffSetValue.Size = new Size(210, 26);
            edit_SetOffSetValue.TabIndex = 152;
            edit_SetOffSetValue.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_MiscHeader
            // 
            Lbl_MiscHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_MiscHeader, 6);
            Lbl_MiscHeader.Dock = DockStyle.Fill;
            Lbl_MiscHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_MiscHeader.ForeColor = Color.White;
            Lbl_MiscHeader.Location = new Point(10, 499);
            Lbl_MiscHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_MiscHeader.Name = "Lbl_MiscHeader";
            Lbl_MiscHeader.Size = new Size(780, 22);
            Lbl_MiscHeader.TabIndex = 5;
            Lbl_MiscHeader.Text = "Client / Server";
            Lbl_MiscHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_ElpisServer
            // 
            Lbl_ElpisServer.Anchor = AnchorStyles.Right;
            Lbl_ElpisServer.AutoSize = true;
            Lbl_ElpisServer.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ElpisServer.Location = new Point(54, 545);
            Lbl_ElpisServer.Name = "Lbl_ElpisServer";
            Lbl_ElpisServer.Size = new Size(80, 18);
            Lbl_ElpisServer.TabIndex = 70;
            Lbl_ElpisServer.Text = "Elpis Server";
            // 
            // edit_ElpisServer
            // 
            edit_ElpisServer.Anchor = AnchorStyles.Left;
            edit_ElpisServer.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ElpisServer.Location = new Point(140, 543);
            edit_ElpisServer.Margin = new Padding(3, 8, 8, 6);
            edit_ElpisServer.Name = "edit_ElpisServer";
            edit_ElpisServer.Size = new Size(104, 24);
            edit_ElpisServer.TabIndex = 160;
            edit_ElpisServer.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // Lbl_extServer
            // 
            Lbl_extServer.Anchor = AnchorStyles.Right;
            Lbl_extServer.AutoSize = true;
            Lbl_extServer.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_extServer.Location = new Point(444, 545);
            Lbl_extServer.Name = "Lbl_extServer";
            Lbl_extServer.Size = new Size(70, 18);
            Lbl_extServer.TabIndex = 71;
            Lbl_extServer.Text = "Ext Server";
            // 
            // edit_extServer
            // 
            edit_extServer.Anchor = AnchorStyles.Left;
            edit_extServer.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_extServer.Location = new Point(520, 543);
            edit_extServer.Margin = new Padding(3, 8, 8, 6);
            edit_extServer.Name = "edit_extServer";
            edit_extServer.Size = new Size(104, 24);
            edit_extServer.TabIndex = 161;
            edit_extServer.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // NetworkConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "NetworkConfigControl";
            Size = new Size(800, 700);
            Load += GSMConfigControl_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // ── Controls 
        private TableLayoutPanel tableLayoutPanel1;

        // Section headers
        private Label Lbl_GeneralHeader;
        private Label Lbl_TCPHeader;
        private Label Lbl_MQTTHeader;
        private Label Lbl_WifiHeader;
        private Label Lbl_SatcomHeader;
        private Label Lbl_MiscHeader;

        // General
        private Label Lbl_Protocol; private ComboBox cmbProtocol;

        // TCP
        private Label Lbl_ServerIP; private TextBox edit_ServerIP;
        private Label Lbl_ServerPort; private TextBox edit_ServerPort;

        // MQTT
        private Label Lbl_Username; private TextBox edit_Username;
        private Label Lbl_Password; private TextBox edit_Password;
        private Label Lbl_MQTTServerIP; private TextBox edit_MQTTServerIP;
        private Label Lbl_MQTTPort; private TextBox edit_MQTTPort;
        private Label Lbl_TopicName; private TextBox edit_TopicName;

        // WiFi
        private Label Lbl_WifiUsername; private TextBox edit_WifiUsername;
        private Label Lbl_WifiPassword; private TextBox edit_WifiPassword;

        // Satcom
        private Label Lbl_SatcomPostTime; private TextBox edit_SatcomPostTime;
        private Label Lbl_SatcomMinSigStr; private TextBox edit_SatcomMinSigStr;
        private Label Lbl_FourGPost; private TextBox edit_FourGPost;
        private Label Lbl_FourGMinStr; private TextBox edit_FourGMinStr;
        private Label Lbl_SetOffSetValue; private TextBox edit_SetOffSetValue;

        // Client / Server
        private Label Lbl_ElpisServer; private CheckBox edit_ElpisServer;
        private Label Lbl_extServer; private CheckBox edit_extServer;
    }
}