using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace Device_Config_Tool.Config
{
    partial class SignalControl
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
            Lbl_SignalControlHeader = new Label();
            Lbl_SignalCount = new Label();
            edit_SignalCount = new ComboBox();
            panelSignals = new Panel();
            Lbl_Signal1 = new Label();
            edit_Signal1 = new TextBox();
            Lbl_Signal2 = new Label();
            edit_Signal2 = new TextBox();
            Lbl_Signal3 = new Label();
            edit_Signal3 = new TextBox();
            Lbl_Signal4 = new Label();
            edit_Signal4 = new TextBox();
            Lbl_Signal5 = new Label();
            edit_Signal5 = new TextBox();
            Lbl_Signal6 = new Label();
            edit_Signal6 = new TextBox();
            Lbl_Signal7 = new Label();
            edit_Signal7 = new TextBox();
            Lbl_Signal8 = new Label();
            edit_Signal8 = new TextBox();
            Lbl_Signal9 = new Label();
            edit_Signal9 = new TextBox();
            Lbl_Signal10 = new Label();
            edit_Signal10 = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            panelSignals.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(Lbl_SignalControlHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(Lbl_SignalCount, 0, 1);
            tableLayoutPanel1.Controls.Add(edit_SignalCount, 1, 1);
            tableLayoutPanel1.Controls.Add(panelSignals, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.Size = new Size(500, 500);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Lbl_SignalControlHeader
            // 
            Lbl_SignalControlHeader.BackColor = Color.SteelBlue;
            Lbl_SignalControlHeader.Dock = DockStyle.Fill;
            tableLayoutPanel1.SetColumnSpan(Lbl_SignalControlHeader, 2);
            Lbl_SignalControlHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SignalControlHeader.ForeColor = Color.White;
            Lbl_SignalControlHeader.Location = new Point(10, 16);
            Lbl_SignalControlHeader.Margin = new Padding(0, 6, 0, 2);
            Lbl_SignalControlHeader.Name = "Lbl_SignalControlHeader";
            Lbl_SignalControlHeader.Size = new Size(480, 27);
            Lbl_SignalControlHeader.TabIndex = 0;
            Lbl_SignalControlHeader.Text = "Signals List Configuration";
            Lbl_SignalControlHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Lbl_SignalCount
            // 
            Lbl_SignalCount.Anchor = AnchorStyles.Right;
            Lbl_SignalCount.AutoSize = true;
            Lbl_SignalCount.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_SignalCount.Location = new Point(25, 54);
            Lbl_SignalCount.Name = "Lbl_SignalCount";
            Lbl_SignalCount.Size = new Size(125, 18);
            Lbl_SignalCount.TabIndex = 1;
            Lbl_SignalCount.Text = "Number of Signals:";

            // 
            // edit_SignalCount
            // 
            edit_SignalCount.Anchor = AnchorStyles.Left;
            edit_SignalCount.DropDownStyle = ComboBoxStyle.DropDownList;
            edit_SignalCount.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_SignalCount.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            edit_SignalCount.Location = new Point(160, 51);
            edit_SignalCount.Margin = new Padding(3, 6, 8, 6);
            edit_SignalCount.Name = "edit_SignalCount";
            edit_SignalCount.Size = new Size(120, 26);
            edit_SignalCount.TabIndex = 2;
            edit_SignalCount.SelectedIndexChanged += ComboBox_SelectionChanged;
            // 
            // panelSignals
            // 
            panelSignals.AutoScroll = true;
            panelSignals.BackColor = Color.Linen;
            panelSignals.Dock = DockStyle.Fill;
            tableLayoutPanel1.SetColumnSpan(panelSignals, 2);
            panelSignals.Location = new Point(13, 93);
            panelSignals.Name = "panelSignals";
            panelSignals.Size = new Size(474, 394);
            panelSignals.TabIndex = 3;

            // 
            // Position all 10 signals vertically (one column)
            // Signal 1
            Lbl_Signal1.AutoSize = true;
            Lbl_Signal1.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal1.Location = new Point(20, 10);
            Lbl_Signal1.Name = "Lbl_Signal1";
            Lbl_Signal1.Size = new Size(58, 17);
            Lbl_Signal1.TabIndex = 10;
            Lbl_Signal1.Text = "Signal 1:";
            Lbl_Signal1.Visible = false;

            edit_Signal1.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal1.Location = new Point(120, 7);
            edit_Signal1.Name = "edit_Signal1";
            edit_Signal1.Size = new Size(250, 24);
            edit_Signal1.TabIndex = 11;
            edit_Signal1.Visible = false;
            edit_Signal1.TextChanged += TextBox_TextChanged;
            //
            // Signal 2
            //
            Lbl_Signal2.AutoSize = true;
            Lbl_Signal2.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal2.Location = new Point(20, 45);
            Lbl_Signal2.Name = "Lbl_Signal2";
            Lbl_Signal2.Size = new Size(58, 17);
            Lbl_Signal2.TabIndex = 12;
            Lbl_Signal2.Text = "Signal 2:";
            Lbl_Signal2.Visible = false;

            edit_Signal2.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal2.Location = new Point(120, 42);
            edit_Signal2.Name = "edit_Signal2";
            edit_Signal2.Size = new Size(250, 24);
            edit_Signal2.TabIndex = 13;
            edit_Signal2.Visible = false;
            edit_Signal2.TextChanged += TextBox_TextChanged;
            //
            // Signal 3
            //
            Lbl_Signal3.AutoSize = true;
            Lbl_Signal3.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal3.Location = new Point(20, 80);
            Lbl_Signal3.Name = "Lbl_Signal3";
            Lbl_Signal3.Size = new Size(58, 17);
            Lbl_Signal3.TabIndex = 14;
            Lbl_Signal3.Text = "Signal 3:";
            Lbl_Signal3.Visible = false;

            edit_Signal3.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal3.Location = new Point(120, 77);
            edit_Signal3.Name = "edit_Signal3";
            edit_Signal3.Size = new Size(250, 24);
            edit_Signal3.TabIndex = 15;
            edit_Signal3.Visible = false;
            edit_Signal3.TextChanged += TextBox_TextChanged;
            //
            // Signal 4
            //
            Lbl_Signal4.AutoSize = true;
            Lbl_Signal4.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal4.Location = new Point(20, 115);
            Lbl_Signal4.Name = "Lbl_Signal4";
            Lbl_Signal4.Size = new Size(58, 17);
            Lbl_Signal4.TabIndex = 16;
            Lbl_Signal4.Text = "Signal 4:";
            Lbl_Signal4.Visible = false;

            edit_Signal4.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal4.Location = new Point(120, 112);
            edit_Signal4.Name = "edit_Signal4";
            edit_Signal4.Size = new Size(250, 24);
            edit_Signal4.TabIndex = 17;
            edit_Signal4.Visible = false;
            edit_Signal4.TextChanged += TextBox_TextChanged;

            // Signal 5
            Lbl_Signal5.AutoSize = true;
            Lbl_Signal5.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal5.Location = new Point(20, 150);
            Lbl_Signal5.Name = "Lbl_Signal5";
            Lbl_Signal5.Size = new Size(58, 17);
            Lbl_Signal5.TabIndex = 18;
            Lbl_Signal5.Text = "Signal 5:";
            Lbl_Signal5.Visible = false;

            edit_Signal5.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal5.Location = new Point(120, 147);
            edit_Signal5.Name = "edit_Signal5";
            edit_Signal5.Size = new Size(250, 24);
            edit_Signal5.TabIndex = 19;
            edit_Signal5.Visible = false;
            edit_Signal5.TextChanged += TextBox_TextChanged;

            // Signal 6
            Lbl_Signal6.AutoSize = true;
            Lbl_Signal6.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal6.Location = new Point(20, 185);
            Lbl_Signal6.Name = "Lbl_Signal6";
            Lbl_Signal6.Size = new Size(58, 17);
            Lbl_Signal6.TabIndex = 20;
            Lbl_Signal6.Text = "Signal 6:";
            Lbl_Signal6.Visible = false;

            edit_Signal6.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal6.Location = new Point(120, 182);
            edit_Signal6.Name = "edit_Signal6";
            edit_Signal6.Size = new Size(250, 24);
            edit_Signal6.TabIndex = 21;
            edit_Signal6.Visible = false;
            edit_Signal6.TextChanged += TextBox_TextChanged;

            // Signal 7
            Lbl_Signal7.AutoSize = true;
            Lbl_Signal7.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal7.Location = new Point(20, 220);
            Lbl_Signal7.Name = "Lbl_Signal7";
            Lbl_Signal7.Size = new Size(58, 17);
            Lbl_Signal7.TabIndex = 22;
            Lbl_Signal7.Text = "Signal 7:";
            Lbl_Signal7.Visible = false;

            edit_Signal7.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal7.Location = new Point(120, 217);
            edit_Signal7.Name = "edit_Signal7";
            edit_Signal7.Size = new Size(250, 24);
            edit_Signal7.TabIndex = 23;
            edit_Signal7.Visible = false;
            edit_Signal7.TextChanged += TextBox_TextChanged;

            // Signal 8
            Lbl_Signal8.AutoSize = true;
            Lbl_Signal8.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal8.Location = new Point(20, 255);
            Lbl_Signal8.Name = "Lbl_Signal8";
            Lbl_Signal8.Size = new Size(58, 17);
            Lbl_Signal8.TabIndex = 24;
            Lbl_Signal8.Text = "Signal 8:";
            Lbl_Signal8.Visible = false;

            edit_Signal8.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal8.Location = new Point(120, 252);
            edit_Signal8.Name = "edit_Signal8";
            edit_Signal8.Size = new Size(250, 24);
            edit_Signal8.TabIndex = 25;
            edit_Signal8.Visible = false;
            edit_Signal8.TextChanged += TextBox_TextChanged;

            // Signal 9
            Lbl_Signal9.AutoSize = true;
            Lbl_Signal9.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal9.Location = new Point(20, 290);
            Lbl_Signal9.Name = "Lbl_Signal9";
            Lbl_Signal9.Size = new Size(58, 17);
            Lbl_Signal9.TabIndex = 26;
            Lbl_Signal9.Text = "Signal 9:";
            Lbl_Signal9.Visible = false;

            edit_Signal9.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal9.Location = new Point(120, 287);
            edit_Signal9.Name = "edit_Signal9";
            edit_Signal9.Size = new Size(250, 24);
            edit_Signal9.TabIndex = 27;
            edit_Signal9.Visible = false;
            edit_Signal9.TextChanged += TextBox_TextChanged;

            // Signal 10
            Lbl_Signal10.AutoSize = true;
            Lbl_Signal10.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point);
            Lbl_Signal10.Location = new Point(20, 325);
            Lbl_Signal10.Name = "Lbl_Signal10";
            Lbl_Signal10.Size = new Size(65, 17);
            Lbl_Signal10.TabIndex = 28;
            Lbl_Signal10.Text = "Signal 10:";
            Lbl_Signal10.Visible = false;

            edit_Signal10.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Signal10.Location = new Point(120, 322);
            edit_Signal10.Name = "edit_Signal10";
            edit_Signal10.Size = new Size(250, 24);
            edit_Signal10.TabIndex = 29;
            edit_Signal10.Visible = false;
            edit_Signal10.TextChanged += TextBox_TextChanged;

            // Add all controls to panelSignals
            panelSignals.Controls.Add(Lbl_Signal1);
            panelSignals.Controls.Add(edit_Signal1);
            panelSignals.Controls.Add(Lbl_Signal2);
            panelSignals.Controls.Add(edit_Signal2);
            panelSignals.Controls.Add(Lbl_Signal3);
            panelSignals.Controls.Add(edit_Signal3);
            panelSignals.Controls.Add(Lbl_Signal4);
            panelSignals.Controls.Add(edit_Signal4);
            panelSignals.Controls.Add(Lbl_Signal5);
            panelSignals.Controls.Add(edit_Signal5);
            panelSignals.Controls.Add(Lbl_Signal6);
            panelSignals.Controls.Add(edit_Signal6);
            panelSignals.Controls.Add(Lbl_Signal7);
            panelSignals.Controls.Add(edit_Signal7);
            panelSignals.Controls.Add(Lbl_Signal8);
            panelSignals.Controls.Add(edit_Signal8);
            panelSignals.Controls.Add(Lbl_Signal9);
            panelSignals.Controls.Add(edit_Signal9);
            panelSignals.Controls.Add(Lbl_Signal10);
            panelSignals.Controls.Add(edit_Signal10);
            // 
            // SignalControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "SignalControl";
            Size = new Size(500, 500);
            Load += SignalControl_Load;

            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panelSignals.ResumeLayout(false);
            panelSignals.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label Lbl_SignalControlHeader;
        private Label Lbl_SignalCount;
        private ComboBox edit_SignalCount;
        private Panel panelSignals;

        private Label Lbl_Signal1;
        private TextBox edit_Signal1;
        private Label Lbl_Signal2;
        private TextBox edit_Signal2;
        private Label Lbl_Signal3;
        private TextBox edit_Signal3;
        private Label Lbl_Signal4;
        private TextBox edit_Signal4;
        private Label Lbl_Signal5;
        private TextBox edit_Signal5;
        private Label Lbl_Signal6;
        private TextBox edit_Signal6;
        private Label Lbl_Signal7;
        private TextBox edit_Signal7;
        private Label Lbl_Signal8;
        private TextBox edit_Signal8;
        private Label Lbl_Signal9;
        private TextBox edit_Signal9;
        private Label Lbl_Signal10;
        private TextBox edit_Signal10;
    }
}