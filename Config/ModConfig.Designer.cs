using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class ModConfig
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
            Lbl_RS232Header = new Label();
            Lbl_RS232_Enable = new Label();
            cmb_RS232_Enable = new ComboBox();
            Lbl_RS232_Name = new Label();
            txt_RS232_Name = new TextBox();
            Lbl_RS232_BaudRate = new Label();
            txt_RS232_BaudRate = new TextBox();
            Lbl_RS232_Parity = new Label();
            txt_RS232_Parity = new TextBox();
            Lbl_RS232_DataBit = new Label();
            txt_RS232_DataBit = new TextBox();
            Lbl_RS232_StopBit = new Label();
            txt_RS232_StopBit = new TextBox();
            Lbl_RS485Header = new Label();
            Lbl_RS485_Enable = new Label();
            cmb_RS485_Enable = new ComboBox();
            Lbl_RS485_Name = new Label();
            cmb_RS485_Name = new ComboBox();
            Lbl_RS485_BaudRate = new Label();
            txt_RS485_BaudRate = new TextBox();
            Lbl_RS485_Parity = new Label();
            cmb_RS485_Parity = new ComboBox();
            Lbl_RS485_DataBit = new Label();
            txt_RS485_DataBit = new TextBox();
            Lbl_RS485_StopBit = new Label();
            txt_RS485_StopBit = new TextBox();
            Lbl_EmailHeader = new Label();
            Lbl_Email_User = new Label();
            txt_Email_User = new TextBox();
            Lbl_Email_Password = new Label();
            txt_Email_Password = new TextBox();
            Lbl_Email_Recipient1 = new Label();
            txt_Email_Recipient1 = new TextBox();
            Lbl_Email_Recipient2 = new Label();
            txt_Email_Recipient2 = new TextBox();
            Lbl_Email_Recipient3 = new Label();
            txt_Email_Recipient3 = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoScroll = true;
            tableLayoutPanel1.BackColor = Color.Linen;
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            tableLayoutPanel1.Controls.Add(Lbl_RS232Header, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_RS232_Enable, 0, 1);
            tableLayoutPanel1.Controls.Add(cmb_RS232_Enable, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_RS232_Name, 3, 1);
            tableLayoutPanel1.Controls.Add(txt_RS232_Name, 4, 1);
            tableLayoutPanel1.Controls.Add(Lbl_RS232_BaudRate, 0, 2);
            tableLayoutPanel1.Controls.Add(txt_RS232_BaudRate, 1, 2);
            tableLayoutPanel1.Controls.Add(Lbl_RS232_Parity, 3, 2);
            tableLayoutPanel1.Controls.Add(txt_RS232_Parity, 4, 2);
            tableLayoutPanel1.Controls.Add(Lbl_RS232_DataBit, 0, 3);
            tableLayoutPanel1.Controls.Add(txt_RS232_DataBit, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_RS232_StopBit, 3, 3);
            tableLayoutPanel1.Controls.Add(txt_RS232_StopBit, 4, 3);
            tableLayoutPanel1.Controls.Add(Lbl_RS485Header, 0, 4);
            tableLayoutPanel1.Controls.Add(Lbl_RS485_Enable, 0, 5);
            tableLayoutPanel1.Controls.Add(cmb_RS485_Enable, 1, 5);
            tableLayoutPanel1.Controls.Add(Lbl_RS485_Name, 3, 5);
            tableLayoutPanel1.Controls.Add(cmb_RS485_Name, 4, 5);
            tableLayoutPanel1.Controls.Add(Lbl_RS485_BaudRate, 0, 6);
            tableLayoutPanel1.Controls.Add(txt_RS485_BaudRate, 1, 6);
            tableLayoutPanel1.Controls.Add(Lbl_RS485_Parity, 3, 6);
            tableLayoutPanel1.Controls.Add(cmb_RS485_Parity, 4, 6);
            tableLayoutPanel1.Controls.Add(Lbl_RS485_DataBit, 0, 7);
            tableLayoutPanel1.Controls.Add(txt_RS485_DataBit, 1, 7);
            tableLayoutPanel1.Controls.Add(Lbl_RS485_StopBit, 3, 7);
            tableLayoutPanel1.Controls.Add(txt_RS485_StopBit, 4, 7);
            tableLayoutPanel1.Controls.Add(Lbl_EmailHeader, 0, 8);
            tableLayoutPanel1.Controls.Add(Lbl_Email_User, 0, 9);
            tableLayoutPanel1.Controls.Add(txt_Email_User, 1, 9);
            tableLayoutPanel1.Controls.Add(Lbl_Email_Password, 0, 10);
            tableLayoutPanel1.Controls.Add(txt_Email_Password, 1, 10);
            tableLayoutPanel1.Controls.Add(Lbl_Email_Recipient1, 3, 9);
            tableLayoutPanel1.Controls.Add(txt_Email_Recipient1, 4, 9);
            tableLayoutPanel1.Controls.Add(Lbl_Email_Recipient2, 3, 10);
            tableLayoutPanel1.Controls.Add(txt_Email_Recipient2, 4, 10);
            tableLayoutPanel1.Controls.Add(Lbl_Email_Recipient3, 3, 11);
            tableLayoutPanel1.Controls.Add(txt_Email_Recipient3, 4, 11);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(20, 10, 20, 10);
            tableLayoutPanel1.RowCount = 13;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.Size = new Size(1000, 720);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_RS232Header
            // 
            Lbl_RS232Header.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_RS232Header, 6);
            Lbl_RS232Header.Dock = DockStyle.Fill;
            Lbl_RS232Header.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232Header.ForeColor = Color.White;
            Lbl_RS232Header.Location = new Point(23, 10);
            Lbl_RS232Header.Name = "Lbl_RS232Header";
            Lbl_RS232Header.Padding = new Padding(10, 0, 0, 0);
            Lbl_RS232Header.Size = new Size(954, 35);
            Lbl_RS232Header.TabIndex = 0;
            Lbl_RS232Header.Text = "RS232 Configuration";
            Lbl_RS232Header.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_RS232_Enable
            // 
            Lbl_RS232_Enable.Anchor = AnchorStyles.Right;
            Lbl_RS232_Enable.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232_Enable.Location = new Point(23, 52);
            Lbl_RS232_Enable.Name = "Lbl_RS232_Enable";
            Lbl_RS232_Enable.Size = new Size(120, 25);
            Lbl_RS232_Enable.TabIndex = 1;
            Lbl_RS232_Enable.Text = "RS232 Mode ";
            Lbl_RS232_Enable.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmb_RS232_Enable
            // 
            cmb_RS232_Enable.Dock = DockStyle.Fill;
            cmb_RS232_Enable.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_RS232_Enable.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_RS232_Enable.Location = new Point(149, 48);
            cmb_RS232_Enable.Name = "cmb_RS232_Enable";
            cmb_RS232_Enable.Size = new Size(306, 23);
            cmb_RS232_Enable.TabIndex = 2;
            cmb_RS232_Enable.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_RS232_Name
            // 
            Lbl_RS232_Name.Anchor = AnchorStyles.Right;
            Lbl_RS232_Name.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232_Name.Location = new Point(513, 52);
            Lbl_RS232_Name.Name = "Lbl_RS232_Name";
            Lbl_RS232_Name.Size = new Size(100, 25);
            Lbl_RS232_Name.TabIndex = 3;
            Lbl_RS232_Name.Text = "RS232 Name ";
            Lbl_RS232_Name.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS232_Name
            // 
            txt_RS232_Name.Dock = DockStyle.Fill;
            txt_RS232_Name.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS232_Name.Location = new Point(619, 48);
            txt_RS232_Name.Name = "txt_RS232_Name";
            txt_RS232_Name.Size = new Size(306, 23);
            txt_RS232_Name.TabIndex = 4;
            txt_RS232_Name.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS232_BaudRate
            // 
            Lbl_RS232_BaudRate.Anchor = AnchorStyles.Right;
            Lbl_RS232_BaudRate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232_BaudRate.Location = new Point(23, 92);
            Lbl_RS232_BaudRate.Name = "Lbl_RS232_BaudRate";
            Lbl_RS232_BaudRate.Size = new Size(120, 25);
            Lbl_RS232_BaudRate.TabIndex = 5;
            Lbl_RS232_BaudRate.Text = "Baud Rate ";
            Lbl_RS232_BaudRate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS232_BaudRate
            // 
            txt_RS232_BaudRate.Dock = DockStyle.Fill;
            txt_RS232_BaudRate.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS232_BaudRate.Location = new Point(149, 88);
            txt_RS232_BaudRate.Name = "txt_RS232_BaudRate";
            txt_RS232_BaudRate.Size = new Size(306, 23);
            txt_RS232_BaudRate.TabIndex = 6;
            txt_RS232_BaudRate.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS232_Parity
            // 
            Lbl_RS232_Parity.Anchor = AnchorStyles.Right;
            Lbl_RS232_Parity.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232_Parity.Location = new Point(513, 92);
            Lbl_RS232_Parity.Name = "Lbl_RS232_Parity";
            Lbl_RS232_Parity.Size = new Size(100, 25);
            Lbl_RS232_Parity.TabIndex = 7;
            Lbl_RS232_Parity.Text = "Parity ";
            Lbl_RS232_Parity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS232_Parity
            // 
            txt_RS232_Parity.Dock = DockStyle.Fill;
            txt_RS232_Parity.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS232_Parity.Location = new Point(619, 88);
            txt_RS232_Parity.Name = "txt_RS232_Parity";
            txt_RS232_Parity.Size = new Size(306, 23);
            txt_RS232_Parity.TabIndex = 8;
            txt_RS232_Parity.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS232_DataBit
            // 
            Lbl_RS232_DataBit.Anchor = AnchorStyles.Right;
            Lbl_RS232_DataBit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232_DataBit.Location = new Point(23, 132);
            Lbl_RS232_DataBit.Name = "Lbl_RS232_DataBit";
            Lbl_RS232_DataBit.Size = new Size(120, 25);
            Lbl_RS232_DataBit.TabIndex = 9;
            Lbl_RS232_DataBit.Text = "Data Bit ";
            Lbl_RS232_DataBit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS232_DataBit
            // 
            txt_RS232_DataBit.Dock = DockStyle.Fill;
            txt_RS232_DataBit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS232_DataBit.Location = new Point(149, 128);
            txt_RS232_DataBit.Name = "txt_RS232_DataBit";
            txt_RS232_DataBit.Size = new Size(306, 23);
            txt_RS232_DataBit.TabIndex = 10;
            txt_RS232_DataBit.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS232_StopBit
            // 
            Lbl_RS232_StopBit.Anchor = AnchorStyles.Right;
            Lbl_RS232_StopBit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS232_StopBit.Location = new Point(513, 132);
            Lbl_RS232_StopBit.Name = "Lbl_RS232_StopBit";
            Lbl_RS232_StopBit.Size = new Size(100, 25);
            Lbl_RS232_StopBit.TabIndex = 11;
            Lbl_RS232_StopBit.Text = "Stop Bit ";
            Lbl_RS232_StopBit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS232_StopBit
            // 
            txt_RS232_StopBit.Dock = DockStyle.Fill;
            txt_RS232_StopBit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS232_StopBit.Location = new Point(619, 128);
            txt_RS232_StopBit.Name = "txt_RS232_StopBit";
            txt_RS232_StopBit.Size = new Size(306, 23);
            txt_RS232_StopBit.TabIndex = 12;
            txt_RS232_StopBit.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS485Header
            // 
            Lbl_RS485Header.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_RS485Header, 6);
            Lbl_RS485Header.Dock = DockStyle.Fill;
            Lbl_RS485Header.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485Header.ForeColor = Color.White;
            Lbl_RS485Header.Location = new Point(23, 165);
            Lbl_RS485Header.Name = "Lbl_RS485Header";
            Lbl_RS485Header.Padding = new Padding(10, 0, 0, 0);
            Lbl_RS485Header.Size = new Size(954, 35);
            Lbl_RS485Header.TabIndex = 13;
            Lbl_RS485Header.Text = "RS485 Configuration";
            Lbl_RS485Header.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_RS485_Enable
            // 
            Lbl_RS485_Enable.Anchor = AnchorStyles.Right;
            Lbl_RS485_Enable.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485_Enable.Location = new Point(23, 207);
            Lbl_RS485_Enable.Name = "Lbl_RS485_Enable";
            Lbl_RS485_Enable.Size = new Size(120, 25);
            Lbl_RS485_Enable.TabIndex = 14;
            Lbl_RS485_Enable.Text = "RS485 Mode ";
            Lbl_RS485_Enable.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmb_RS485_Enable
            // 
            cmb_RS485_Enable.Dock = DockStyle.Fill;
            cmb_RS485_Enable.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_RS485_Enable.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_RS485_Enable.Location = new Point(149, 203);
            cmb_RS485_Enable.Name = "cmb_RS485_Enable";
            cmb_RS485_Enable.Size = new Size(306, 23);
            cmb_RS485_Enable.TabIndex = 15;
            cmb_RS485_Enable.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // Lbl_RS485_Name
            // 
            Lbl_RS485_Name.Anchor = AnchorStyles.Right;
            Lbl_RS485_Name.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485_Name.Location = new Point(513, 207);
            Lbl_RS485_Name.Name = "Lbl_RS485_Name";
            Lbl_RS485_Name.Size = new Size(100, 25);
            Lbl_RS485_Name.TabIndex = 16;
            Lbl_RS485_Name.Text = "RS485 Name ";
            Lbl_RS485_Name.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmb_RS485_Name
            // 
            cmb_RS485_Name.Dock = DockStyle.Fill;
            cmb_RS485_Name.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_RS485_Name.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_RS485_Name.Location = new Point(619, 206);
            cmb_RS485_Name.Margin = new Padding(3, 6, 8, 6);
            cmb_RS485_Name.Name = "cmb_RS485_Name";
            cmb_RS485_Name.Size = new Size(301, 26);
            cmb_RS485_Name.TabIndex = 2;
            cmb_RS485_Name.SelectedIndexChanged += RS485_SelectionChanged;
            // 
            // Lbl_RS485_BaudRate
            // 
            Lbl_RS485_BaudRate.Anchor = AnchorStyles.Right;
            Lbl_RS485_BaudRate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485_BaudRate.Location = new Point(23, 247);
            Lbl_RS485_BaudRate.Name = "Lbl_RS485_BaudRate";
            Lbl_RS485_BaudRate.Size = new Size(120, 25);
            Lbl_RS485_BaudRate.TabIndex = 18;
            Lbl_RS485_BaudRate.Text = "Baud Rate ";
            Lbl_RS485_BaudRate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS485_BaudRate
            // 
            txt_RS485_BaudRate.Dock = DockStyle.Fill;
            txt_RS485_BaudRate.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS485_BaudRate.Location = new Point(149, 243);
            txt_RS485_BaudRate.Name = "txt_RS485_BaudRate";
            txt_RS485_BaudRate.Size = new Size(306, 23);
            txt_RS485_BaudRate.TabIndex = 19;
            txt_RS485_BaudRate.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS485_Parity
            // 
            Lbl_RS485_Parity.Anchor = AnchorStyles.Right;
            Lbl_RS485_Parity.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485_Parity.Location = new Point(513, 247);
            Lbl_RS485_Parity.Name = "Lbl_RS485_Parity";
            Lbl_RS485_Parity.Size = new Size(100, 25);
            Lbl_RS485_Parity.TabIndex = 20;
            Lbl_RS485_Parity.Text = "Parity ";
            Lbl_RS485_Parity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmb_RS485_Parity
            // 
            cmb_RS485_Parity.Dock = DockStyle.Fill;
            cmb_RS485_Parity.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cmb_RS485_Parity.Location = new Point(619, 243);
            cmb_RS485_Parity.Name = "cmb_RS485_Parity";
            cmb_RS485_Parity.Size = new Size(306, 23);
            cmb_RS485_Parity.TabIndex = 21;
            cmb_RS485_Parity.SelectedIndexChanged += ComboBox_SelectedChanged;
            // 
            // Lbl_RS485_DataBit
            // 
            Lbl_RS485_DataBit.Anchor = AnchorStyles.Right;
            Lbl_RS485_DataBit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485_DataBit.Location = new Point(23, 287);
            Lbl_RS485_DataBit.Name = "Lbl_RS485_DataBit";
            Lbl_RS485_DataBit.Size = new Size(120, 25);
            Lbl_RS485_DataBit.TabIndex = 22;
            Lbl_RS485_DataBit.Text = "Data Bit ";
            Lbl_RS485_DataBit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS485_DataBit
            // 
            txt_RS485_DataBit.Dock = DockStyle.Fill;
            txt_RS485_DataBit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS485_DataBit.Location = new Point(149, 283);
            txt_RS485_DataBit.Name = "txt_RS485_DataBit";
            txt_RS485_DataBit.Size = new Size(306, 23);
            txt_RS485_DataBit.TabIndex = 23;
            txt_RS485_DataBit.TextChanged += Text_TextChanged;
            // 
            // Lbl_RS485_StopBit
            // 
            Lbl_RS485_StopBit.Anchor = AnchorStyles.Right;
            Lbl_RS485_StopBit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_RS485_StopBit.Location = new Point(513, 287);
            Lbl_RS485_StopBit.Name = "Lbl_RS485_StopBit";
            Lbl_RS485_StopBit.Size = new Size(100, 25);
            Lbl_RS485_StopBit.TabIndex = 24;
            Lbl_RS485_StopBit.Text = "Stop Bit ";
            Lbl_RS485_StopBit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_RS485_StopBit
            // 
            txt_RS485_StopBit.Dock = DockStyle.Fill;
            txt_RS485_StopBit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_RS485_StopBit.Location = new Point(619, 283);
            txt_RS485_StopBit.Name = "txt_RS485_StopBit";
            txt_RS485_StopBit.Size = new Size(306, 23);
            txt_RS485_StopBit.TabIndex = 25;
            txt_RS485_StopBit.TextChanged += Text_TextChanged;
            //
            // Lbl_EmailHeader
            //
            Lbl_EmailHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_EmailHeader, 6);
            Lbl_EmailHeader.Dock = DockStyle.Fill;
            Lbl_EmailHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_EmailHeader.ForeColor = Color.White;
            Lbl_EmailHeader.Location = new Point(23, 320);
            Lbl_EmailHeader.Name = "Lbl_EmailHeader";
            Lbl_EmailHeader.Padding = new Padding(10, 0, 0, 0);
            Lbl_EmailHeader.Size = new Size(954, 35);
            Lbl_EmailHeader.TabIndex = 26;
            Lbl_EmailHeader.Text = "Email";
            Lbl_EmailHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Lbl_Email_User
            //
            Lbl_Email_User.Anchor = AnchorStyles.Right;
            Lbl_Email_User.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Email_User.Location = new Point(23, 362);
            Lbl_Email_User.Name = "Lbl_Email_User";
            Lbl_Email_User.Size = new Size(120, 25);
            Lbl_Email_User.TabIndex = 27;
            Lbl_Email_User.Text = "User ";
            Lbl_Email_User.TextAlign = ContentAlignment.MiddleRight;
            //
            // txt_Email_User
            //
            txt_Email_User.Dock = DockStyle.Fill;
            txt_Email_User.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Email_User.Location = new Point(149, 358);
            txt_Email_User.Name = "txt_Email_User";
            txt_Email_User.Size = new Size(306, 23);
            txt_Email_User.TabIndex = 28;
            txt_Email_User.TextChanged += Text_TextChanged;
            //
            // Lbl_Email_Password
            //
            Lbl_Email_Password.Anchor = AnchorStyles.Right;
            Lbl_Email_Password.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Email_Password.Location = new Point(23, 402);
            Lbl_Email_Password.Name = "Lbl_Email_Password";
            Lbl_Email_Password.Size = new Size(120, 25);
            Lbl_Email_Password.TabIndex = 29;
            Lbl_Email_Password.Text = "Password ";
            Lbl_Email_Password.TextAlign = ContentAlignment.MiddleRight;
            //
            // txt_Email_Password
            //
            txt_Email_Password.Dock = DockStyle.Fill;
            txt_Email_Password.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Email_Password.Location = new Point(149, 398);
            txt_Email_Password.Name = "txt_Email_Password";
            txt_Email_Password.Size = new Size(306, 23);
            txt_Email_Password.TabIndex = 30;
            txt_Email_Password.TextChanged += Text_TextChanged;
            //
            // Lbl_Email_Recipient1
            //
            Lbl_Email_Recipient1.Anchor = AnchorStyles.Right;
            Lbl_Email_Recipient1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Email_Recipient1.Location = new Point(513, 362);
            Lbl_Email_Recipient1.Name = "Lbl_Email_Recipient1";
            Lbl_Email_Recipient1.Size = new Size(100, 25);
            Lbl_Email_Recipient1.TabIndex = 31;
            Lbl_Email_Recipient1.Text = "Recipient 1 ";
            Lbl_Email_Recipient1.TextAlign = ContentAlignment.MiddleRight;
            //
            // txt_Email_Recipient1
            //
            txt_Email_Recipient1.Dock = DockStyle.Fill;
            txt_Email_Recipient1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Email_Recipient1.Location = new Point(619, 358);
            txt_Email_Recipient1.Name = "txt_Email_Recipient1";
            txt_Email_Recipient1.Size = new Size(306, 23);
            txt_Email_Recipient1.TabIndex = 32;
            txt_Email_Recipient1.TextChanged += Text_TextChanged;
            //
            // Lbl_Email_Recipient2
            //
            Lbl_Email_Recipient2.Anchor = AnchorStyles.Right;
            Lbl_Email_Recipient2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Email_Recipient2.Location = new Point(513, 402);
            Lbl_Email_Recipient2.Name = "Lbl_Email_Recipient2";
            Lbl_Email_Recipient2.Size = new Size(100, 25);
            Lbl_Email_Recipient2.TabIndex = 33;
            Lbl_Email_Recipient2.Text = "Recipient 2 ";
            Lbl_Email_Recipient2.TextAlign = ContentAlignment.MiddleRight;
            //
            // txt_Email_Recipient2
            //
            txt_Email_Recipient2.Dock = DockStyle.Fill;
            txt_Email_Recipient2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Email_Recipient2.Location = new Point(619, 398);
            txt_Email_Recipient2.Name = "txt_Email_Recipient2";
            txt_Email_Recipient2.Size = new Size(306, 23);
            txt_Email_Recipient2.TabIndex = 34;
            txt_Email_Recipient2.TextChanged += Text_TextChanged;
            //
            // Lbl_Email_Recipient3
            //
            Lbl_Email_Recipient3.Anchor = AnchorStyles.Right;
            Lbl_Email_Recipient3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Email_Recipient3.Location = new Point(513, 442);
            Lbl_Email_Recipient3.Name = "Lbl_Email_Recipient3";
            Lbl_Email_Recipient3.Size = new Size(100, 25);
            Lbl_Email_Recipient3.TabIndex = 35;
            Lbl_Email_Recipient3.Text = "Recipient 3 ";
            Lbl_Email_Recipient3.TextAlign = ContentAlignment.MiddleRight;
            //
            // txt_Email_Recipient3
            //
            txt_Email_Recipient3.Dock = DockStyle.Fill;
            txt_Email_Recipient3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txt_Email_Recipient3.Location = new Point(619, 438);
            txt_Email_Recipient3.Name = "txt_Email_Recipient3";
            txt_Email_Recipient3.Size = new Size(306, 23);
            txt_Email_Recipient3.TabIndex = 36;
            txt_Email_Recipient3.TextChanged += Text_TextChanged;
            //
            // ModConfig
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            Name = "ModConfig";
            Size = new Size(1000, 720);
            Load += ModConfig_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        // RS232
        private Label Lbl_RS232Header;
        private Label Lbl_RS232_Enable;
        private ComboBox cmb_RS232_Enable;
        private Label Lbl_RS232_Name;
        private TextBox txt_RS232_Name;
        private Label Lbl_RS232_BaudRate;
        private TextBox txt_RS232_BaudRate;
        private Label Lbl_RS232_Parity;
        private TextBox txt_RS232_Parity;
        private Label Lbl_RS232_DataBit;
        private TextBox txt_RS232_DataBit;
        private Label Lbl_RS232_StopBit;
        private TextBox txt_RS232_StopBit;

        // RS485
        private Label Lbl_RS485Header;
        private Label Lbl_RS485_Enable;
        private ComboBox cmb_RS485_Enable;
        private Label Lbl_RS485_Name;
        private ComboBox cmb_RS485_Name;
        private Label Lbl_RS485_BaudRate;
        private TextBox txt_RS485_BaudRate;
        private Label Lbl_RS485_Parity;
        private ComboBox cmb_RS485_Parity;
        private Label Lbl_RS485_DataBit;
        private TextBox txt_RS485_DataBit;
        private Label Lbl_RS485_StopBit;
        private TextBox txt_RS485_StopBit;

        // Email
        private Label Lbl_EmailHeader;
        private Label Lbl_Email_User;
        private TextBox txt_Email_User;
        private Label Lbl_Email_Password;
        private TextBox txt_Email_Password;
        private Label Lbl_Email_Recipient1;
        private TextBox txt_Email_Recipient1;
        private Label Lbl_Email_Recipient2;
        private TextBox txt_Email_Recipient2;
        private Label Lbl_Email_Recipient3;
        private TextBox txt_Email_Recipient3;

    }
}