using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class ElapsedTime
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
            Lbl_ChannelHeader = new Label();
            Lbl_Protocol = new Label();
            cmbProtocol = new ComboBox();
            Lbl_HotHeader = new Label();
            Lbl_BuzzTime = new Label();
            edit_BuzzTime = new TextBox();
            Lbl_ElapsedTime = new Label();
            edit_ElapsedTime = new TextBox();
            Lbl_NonBuzzStTime = new Label();
            edit_NonBuzzStTime = new TextBox();
            Lbl_NonBuzzEndTime = new Label();
            edit_NonBuzzEndTime = new TextBox();
            Lbl_ContinousBuzz = new Label();
            edit_ContinousBuzz = new TextBox();
            Lbl_ColdHeader = new Label();
            Lbl_BuzzTimeCold = new Label();
            edit_BuzzTimeCold = new TextBox();
            Lbl_ElapsedTimeCold = new Label();
            edit_ElapsedTimeCold = new TextBox();
            Lbl_NonBuzzStTimeCold = new Label();
            edit_NonBuzzStTimeCold = new TextBox();
            Lbl_NonBuzzEndTimeCold = new Label();
            edit_NonBuzzEndTimeCold = new TextBox();
            Lbl_ContinousBuzzCold = new Label();
            edit_ContinousBuzzCold = new TextBox();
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
            tableLayoutPanel1.Controls.Add(Lbl_ChannelHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_Protocol, 0, 1);
            tableLayoutPanel1.Controls.Add(cmbProtocol, 1, 1);
            tableLayoutPanel1.Controls.Add(Lbl_HotHeader, 0, 2);
            tableLayoutPanel1.Controls.Add(Lbl_BuzzTime, 0, 3);
            tableLayoutPanel1.Controls.Add(edit_BuzzTime, 1, 3);
            tableLayoutPanel1.Controls.Add(Lbl_ElapsedTime, 3, 3);
            tableLayoutPanel1.Controls.Add(edit_ElapsedTime, 4, 3);
            tableLayoutPanel1.Controls.Add(Lbl_NonBuzzStTime, 0, 4);
            tableLayoutPanel1.Controls.Add(edit_NonBuzzStTime, 1, 4);
            tableLayoutPanel1.Controls.Add(Lbl_NonBuzzEndTime, 3, 4);
            tableLayoutPanel1.Controls.Add(edit_NonBuzzEndTime, 4, 4);
            tableLayoutPanel1.Controls.Add(Lbl_ContinousBuzz, 0, 5);
            tableLayoutPanel1.Controls.Add(edit_ContinousBuzz, 1, 5);
            tableLayoutPanel1.Controls.Add(Lbl_ColdHeader, 0, 6);
            tableLayoutPanel1.Controls.Add(Lbl_BuzzTimeCold, 0, 7);
            tableLayoutPanel1.Controls.Add(edit_BuzzTimeCold, 1, 7);
            tableLayoutPanel1.Controls.Add(Lbl_ElapsedTimeCold, 3, 7);
            tableLayoutPanel1.Controls.Add(edit_ElapsedTimeCold, 4, 7);
            tableLayoutPanel1.Controls.Add(Lbl_NonBuzzStTimeCold, 0, 8);
            tableLayoutPanel1.Controls.Add(edit_NonBuzzStTimeCold, 1, 8);
            tableLayoutPanel1.Controls.Add(Lbl_NonBuzzEndTimeCold, 3, 8);
            tableLayoutPanel1.Controls.Add(edit_NonBuzzEndTimeCold, 4, 8);
            tableLayoutPanel1.Controls.Add(Lbl_ContinousBuzzCold, 0, 9);
            tableLayoutPanel1.Controls.Add(edit_ContinousBuzzCold, 1, 9);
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
            // Lbl_ChannelHeader
            // 
            Lbl_ChannelHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_ChannelHeader, 6);
            Lbl_ChannelHeader.Dock = DockStyle.Fill;
            Lbl_ChannelHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ChannelHeader.ForeColor = Color.White;
            Lbl_ChannelHeader.Location = new Point(10, 16);
            Lbl_ChannelHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_ChannelHeader.Name = "Lbl_ChannelHeader";
            Lbl_ChannelHeader.Size = new Size(780, 22);
            Lbl_ChannelHeader.TabIndex = 0;
            Lbl_ChannelHeader.Text = "Channel Selection";
            Lbl_ChannelHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_Protocol
            // 
            Lbl_Protocol.Anchor = AnchorStyles.Right;
            Lbl_Protocol.AutoSize = true;
            Lbl_Protocol.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Protocol.Location = new Point(13, 49);
            Lbl_Protocol.Name = "Lbl_Protocol";
            Lbl_Protocol.Size = new Size(120, 18);
            Lbl_Protocol.TabIndex = 10;
            Lbl_Protocol.Text = "Channel Selection";
            // 
            // cmbProtocol
            // 
            cmbProtocol.Dock = DockStyle.Fill;
            cmbProtocol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProtocol.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmbProtocol.Location = new Point(139, 46);
            cmbProtocol.Margin = new Padding(3, 6, 8, 6);
            cmbProtocol.Name = "cmbProtocol";
            cmbProtocol.Size = new Size(208, 26);
            cmbProtocol.TabIndex = 11;
            cmbProtocol.SelectedIndexChanged += CmbProtocol_Selected;
            // 
            // Lbl_HotHeader
            // 
            Lbl_HotHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_HotHeader, 6);
            Lbl_HotHeader.Dock = DockStyle.Fill;
            Lbl_HotHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_HotHeader.ForeColor = Color.White;
            Lbl_HotHeader.Location = new Point(10, 83);
            Lbl_HotHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_HotHeader.Name = "Lbl_HotHeader";
            Lbl_HotHeader.Size = new Size(780, 22);
            Lbl_HotHeader.TabIndex = 1;
            Lbl_HotHeader.Text = "Channel 1";
            Lbl_HotHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_BuzzTime
            // 
            Lbl_BuzzTime.Anchor = AnchorStyles.Right;
            Lbl_BuzzTime.AutoSize = true;
            Lbl_BuzzTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_BuzzTime.Location = new Point(63, 116);
            Lbl_BuzzTime.Name = "Lbl_BuzzTime";
            Lbl_BuzzTime.Size = new Size(70, 18);
            Lbl_BuzzTime.TabIndex = 20;
            Lbl_BuzzTime.Text = "Buzz Time";
            // 
            // edit_BuzzTime
            // 
            edit_BuzzTime.Dock = DockStyle.Fill;
            edit_BuzzTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_BuzzTime.Location = new Point(139, 113);
            edit_BuzzTime.Margin = new Padding(3, 6, 8, 6);
            edit_BuzzTime.MaxLength = 50;
            edit_BuzzTime.Name = "edit_BuzzTime";
            edit_BuzzTime.Size = new Size(208, 26);
            edit_BuzzTime.TabIndex = 21;
            edit_BuzzTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ElapsedTime
            // 
            Lbl_ElapsedTime.Anchor = AnchorStyles.Right;
            Lbl_ElapsedTime.AutoSize = true;
            Lbl_ElapsedTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ElapsedTime.Location = new Point(433, 116);
            Lbl_ElapsedTime.Name = "Lbl_ElapsedTime";
            Lbl_ElapsedTime.Size = new Size(90, 18);
            Lbl_ElapsedTime.TabIndex = 22;
            Lbl_ElapsedTime.Text = "Elapsed Time";
            // 
            // edit_ElapsedTime
            // 
            edit_ElapsedTime.Dock = DockStyle.Fill;
            edit_ElapsedTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ElapsedTime.Location = new Point(529, 113);
            edit_ElapsedTime.Margin = new Padding(3, 6, 8, 6);
            edit_ElapsedTime.MaxLength = 10;
            edit_ElapsedTime.Name = "edit_ElapsedTime";
            edit_ElapsedTime.Size = new Size(208, 26);
            edit_ElapsedTime.TabIndex = 23;
            edit_ElapsedTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_NonBuzzStTime
            // 
            Lbl_NonBuzzStTime.Anchor = AnchorStyles.Right;
            Lbl_NonBuzzStTime.AutoSize = true;
            Lbl_NonBuzzStTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_NonBuzzStTime.Location = new Point(22, 153);
            Lbl_NonBuzzStTime.Name = "Lbl_NonBuzzStTime";
            Lbl_NonBuzzStTime.Size = new Size(111, 18);
            Lbl_NonBuzzStTime.TabIndex = 24;
            Lbl_NonBuzzStTime.Text = "NonBuzz St Time";
            // 
            // edit_NonBuzzStTime
            // 
            edit_NonBuzzStTime.Dock = DockStyle.Fill;
            edit_NonBuzzStTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_NonBuzzStTime.Location = new Point(139, 150);
            edit_NonBuzzStTime.Margin = new Padding(3, 6, 8, 6);
            edit_NonBuzzStTime.MaxLength = 50;
            edit_NonBuzzStTime.Name = "edit_NonBuzzStTime";
            edit_NonBuzzStTime.Size = new Size(208, 26);
            edit_NonBuzzStTime.TabIndex = 25;
            edit_NonBuzzStTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_NonBuzzEndTime
            // 
            Lbl_NonBuzzEndTime.Anchor = AnchorStyles.Right;
            Lbl_NonBuzzEndTime.AutoSize = true;
            Lbl_NonBuzzEndTime.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_NonBuzzEndTime.Location = new Point(401, 153);
            Lbl_NonBuzzEndTime.Name = "Lbl_NonBuzzEndTime";
            Lbl_NonBuzzEndTime.Size = new Size(122, 18);
            Lbl_NonBuzzEndTime.TabIndex = 26;
            Lbl_NonBuzzEndTime.Text = "NonBuzz End Time";
            // 
            // edit_NonBuzzEndTime
            // 
            edit_NonBuzzEndTime.Dock = DockStyle.Fill;
            edit_NonBuzzEndTime.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_NonBuzzEndTime.Location = new Point(529, 150);
            edit_NonBuzzEndTime.Margin = new Padding(3, 6, 8, 6);
            edit_NonBuzzEndTime.MaxLength = 50;
            edit_NonBuzzEndTime.Name = "edit_NonBuzzEndTime";
            edit_NonBuzzEndTime.Size = new Size(208, 26);
            edit_NonBuzzEndTime.TabIndex = 27;
            edit_NonBuzzEndTime.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ContinousBuzz
            // 
            Lbl_ContinousBuzz.Anchor = AnchorStyles.Right;
            Lbl_ContinousBuzz.AutoSize = true;
            Lbl_ContinousBuzz.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ContinousBuzz.Location = new Point(31, 190);
            Lbl_ContinousBuzz.Name = "Lbl_ContinousBuzz";
            Lbl_ContinousBuzz.Size = new Size(102, 18);
            Lbl_ContinousBuzz.TabIndex = 28;
            Lbl_ContinousBuzz.Text = "Continous Buzz";
            // 
            // edit_ContinousBuzz
            // 
            edit_ContinousBuzz.Dock = DockStyle.Fill;
            edit_ContinousBuzz.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ContinousBuzz.Location = new Point(139, 187);
            edit_ContinousBuzz.Margin = new Padding(3, 6, 8, 6);
            edit_ContinousBuzz.MaxLength = 100;
            edit_ContinousBuzz.Name = "edit_ContinousBuzz";
            edit_ContinousBuzz.Size = new Size(208, 26);
            edit_ContinousBuzz.TabIndex = 29;
            edit_ContinousBuzz.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ColdHeader
            // 
            Lbl_ColdHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(Lbl_ColdHeader, 6);
            Lbl_ColdHeader.Dock = DockStyle.Fill;
            Lbl_ColdHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ColdHeader.ForeColor = Color.White;
            Lbl_ColdHeader.Location = new Point(10, 224);
            Lbl_ColdHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_ColdHeader.Name = "Lbl_ColdHeader";
            Lbl_ColdHeader.Size = new Size(780, 22);
            Lbl_ColdHeader.TabIndex = 2;
            Lbl_ColdHeader.Text = "Channel 2";
            Lbl_ColdHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_BuzzTimeCold
            // 
            Lbl_BuzzTimeCold.Anchor = AnchorStyles.Right;
            Lbl_BuzzTimeCold.AutoSize = true;
            Lbl_BuzzTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_BuzzTimeCold.Location = new Point(63, 257);
            Lbl_BuzzTimeCold.Name = "Lbl_BuzzTimeCold";
            Lbl_BuzzTimeCold.Size = new Size(70, 18);
            Lbl_BuzzTimeCold.TabIndex = 30;
            Lbl_BuzzTimeCold.Text = "Buzz Time";
            // 
            // edit_BuzzTimeCold
            // 
            edit_BuzzTimeCold.Dock = DockStyle.Fill;
            edit_BuzzTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_BuzzTimeCold.Location = new Point(139, 254);
            edit_BuzzTimeCold.Margin = new Padding(3, 6, 8, 6);
            edit_BuzzTimeCold.MaxLength = 10;
            edit_BuzzTimeCold.Name = "edit_BuzzTimeCold";
            edit_BuzzTimeCold.Size = new Size(208, 26);
            edit_BuzzTimeCold.TabIndex = 31;
            edit_BuzzTimeCold.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ElapsedTimeCold
            // 
            Lbl_ElapsedTimeCold.Anchor = AnchorStyles.Right;
            Lbl_ElapsedTimeCold.AutoSize = true;
            Lbl_ElapsedTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ElapsedTimeCold.Location = new Point(433, 257);
            Lbl_ElapsedTimeCold.Name = "Lbl_ElapsedTimeCold";
            Lbl_ElapsedTimeCold.Size = new Size(90, 18);
            Lbl_ElapsedTimeCold.TabIndex = 32;
            Lbl_ElapsedTimeCold.Text = "Elapsed Time";
            // 
            // edit_ElapsedTimeCold
            // 
            edit_ElapsedTimeCold.Dock = DockStyle.Fill;
            edit_ElapsedTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ElapsedTimeCold.Location = new Point(529, 254);
            edit_ElapsedTimeCold.Margin = new Padding(3, 6, 8, 6);
            edit_ElapsedTimeCold.MaxLength = 100;
            edit_ElapsedTimeCold.Name = "edit_ElapsedTimeCold";
            edit_ElapsedTimeCold.Size = new Size(208, 26);
            edit_ElapsedTimeCold.TabIndex = 33;
            edit_ElapsedTimeCold.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_NonBuzzStTimeCold
            // 
            Lbl_NonBuzzStTimeCold.Anchor = AnchorStyles.Right;
            Lbl_NonBuzzStTimeCold.AutoSize = true;
            Lbl_NonBuzzStTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_NonBuzzStTimeCold.Location = new Point(22, 294);
            Lbl_NonBuzzStTimeCold.Name = "Lbl_NonBuzzStTimeCold";
            Lbl_NonBuzzStTimeCold.Size = new Size(111, 18);
            Lbl_NonBuzzStTimeCold.TabIndex = 34;
            Lbl_NonBuzzStTimeCold.Text = "NonBuzz St Time";
            // 
            // edit_NonBuzzStTimeCold
            // 
            edit_NonBuzzStTimeCold.Dock = DockStyle.Fill;
            edit_NonBuzzStTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_NonBuzzStTimeCold.Location = new Point(139, 291);
            edit_NonBuzzStTimeCold.Margin = new Padding(3, 6, 8, 6);
            edit_NonBuzzStTimeCold.MaxLength = 100;
            edit_NonBuzzStTimeCold.Name = "edit_NonBuzzStTimeCold";
            edit_NonBuzzStTimeCold.Size = new Size(208, 26);
            edit_NonBuzzStTimeCold.TabIndex = 35;
            edit_NonBuzzStTimeCold.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_NonBuzzEndTimeCold
            // 
            Lbl_NonBuzzEndTimeCold.Anchor = AnchorStyles.Right;
            Lbl_NonBuzzEndTimeCold.AutoSize = true;
            Lbl_NonBuzzEndTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_NonBuzzEndTimeCold.Location = new Point(401, 294);
            Lbl_NonBuzzEndTimeCold.Name = "Lbl_NonBuzzEndTimeCold";
            Lbl_NonBuzzEndTimeCold.Size = new Size(122, 18);
            Lbl_NonBuzzEndTimeCold.TabIndex = 36;
            Lbl_NonBuzzEndTimeCold.Text = "NonBuzz End Time";
            // 
            // edit_NonBuzzEndTimeCold
            // 
            edit_NonBuzzEndTimeCold.Dock = DockStyle.Fill;
            edit_NonBuzzEndTimeCold.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_NonBuzzEndTimeCold.Location = new Point(529, 291);
            edit_NonBuzzEndTimeCold.Margin = new Padding(3, 6, 8, 6);
            edit_NonBuzzEndTimeCold.MaxLength = 100;
            edit_NonBuzzEndTimeCold.Name = "edit_NonBuzzEndTimeCold";
            edit_NonBuzzEndTimeCold.Size = new Size(208, 26);
            edit_NonBuzzEndTimeCold.TabIndex = 37;
            edit_NonBuzzEndTimeCold.TextChanged += TextBox_TextChanged;
            // 
            // Lbl_ContinousBuzzCold
            // 
            Lbl_ContinousBuzzCold.Anchor = AnchorStyles.Right;
            Lbl_ContinousBuzzCold.AutoSize = true;
            Lbl_ContinousBuzzCold.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_ContinousBuzzCold.Location = new Point(31, 331);
            Lbl_ContinousBuzzCold.Name = "Lbl_ContinousBuzzCold";
            Lbl_ContinousBuzzCold.Size = new Size(102, 18);
            Lbl_ContinousBuzzCold.TabIndex = 38;
            Lbl_ContinousBuzzCold.Text = "Continous Buzz";
            // 
            // edit_ContinousBuzzCold
            // 
            edit_ContinousBuzzCold.Dock = DockStyle.Fill;
            edit_ContinousBuzzCold.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_ContinousBuzzCold.Location = new Point(139, 328);
            edit_ContinousBuzzCold.Margin = new Padding(3, 6, 8, 6);
            edit_ContinousBuzzCold.MaxLength = 100;
            edit_ContinousBuzzCold.Name = "edit_ContinousBuzzCold";
            edit_ContinousBuzzCold.Size = new Size(208, 26);
            edit_ContinousBuzzCold.TabIndex = 39;
            edit_ContinousBuzzCold.TextChanged += TextBox_TextChanged;
            // 
            // ElapsedTime
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "ElapsedTime";
            Size = new Size(800, 550);
            Load += ElapsedTime_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        private Label Lbl_ChannelHeader;
        private Label Lbl_HotHeader;
        private Label Lbl_ColdHeader;

        private Label Lbl_Protocol;
        private ComboBox cmbProtocol;

        private Label Lbl_BuzzTime; private TextBox edit_BuzzTime;
        private Label Lbl_ElapsedTime; private TextBox edit_ElapsedTime;
        private Label Lbl_NonBuzzStTime; private TextBox edit_NonBuzzStTime;
        private Label Lbl_NonBuzzEndTime; private TextBox edit_NonBuzzEndTime;
        private Label Lbl_ContinousBuzz; private TextBox edit_ContinousBuzz;

        private Label Lbl_BuzzTimeCold; private TextBox edit_BuzzTimeCold;
        private Label Lbl_ElapsedTimeCold; private TextBox edit_ElapsedTimeCold;
        private Label Lbl_NonBuzzStTimeCold; private TextBox edit_NonBuzzStTimeCold;
        private Label Lbl_NonBuzzEndTimeCold; private TextBox edit_NonBuzzEndTimeCold;
        private Label Lbl_ContinousBuzzCold; private TextBox edit_ContinousBuzzCold;
    }
}