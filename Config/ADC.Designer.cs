using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Device_Config_Tool.Config
{
    partial class ADC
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
            lblFrequencyHeader = new Label();
            lblSignal0 = new Label();
            txtSignal0 = new TextBox();
            lblSignal1 = new Label();
            txtSignal1 = new TextBox();
            lblSignal2 = new Label();
            txtSignal2 = new TextBox();
            lblSignal3 = new Label();
            txtSignal3 = new TextBox();
            lblGainHeader = new Label();
            lblGain0 = new Label();
            txtGain0 = new TextBox();
            lblGain1 = new Label();
            txtGain1 = new TextBox();
            lblGain2 = new Label();
            txtGain2 = new TextBox();
            lblGain3 = new Label();
            txtGain3 = new TextBox();
            lblOffsetHeader = new Label();
            lblOffset0 = new Label();
            txtOffset0 = new TextBox();
            lblOffset1 = new Label();
            txtOffset1 = new TextBox();
            lblOffset2 = new Label();
            txtOffset2 = new TextBox();
            lblOffset3 = new Label();
            txtOffset3 = new TextBox();
            lblAdcHeader = new Label();
            lblVoltageMax = new Label();
            txtVoltageMax = new TextBox();
            lblVoltageMin = new Label();
            txtVoltageMin = new TextBox();
            lblGainMax = new Label();
            txtGainMax = new TextBox();
            lblGainMin = new Label();
            txtGainMin = new TextBox();
            lblRmsHeader = new Label();
            lblRmsWindow = new Label();
            cmd_RmsWindow = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Linen;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(lblFrequencyHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(lblSignal0, 0, 1);
            tableLayoutPanel1.Controls.Add(txtSignal0, 1, 1);
            tableLayoutPanel1.Controls.Add(lblSignal1, 2, 1);
            tableLayoutPanel1.Controls.Add(txtSignal1, 3, 1);
            tableLayoutPanel1.Controls.Add(lblSignal2, 0, 2);
            tableLayoutPanel1.Controls.Add(txtSignal2, 1, 2);
            tableLayoutPanel1.Controls.Add(lblSignal3, 2, 2);
            tableLayoutPanel1.Controls.Add(txtSignal3, 3, 2);
            tableLayoutPanel1.Controls.Add(lblGainHeader, 0, 4);
            tableLayoutPanel1.Controls.Add(lblGain0, 0, 5);
            tableLayoutPanel1.Controls.Add(txtGain0, 1, 5);
            tableLayoutPanel1.Controls.Add(lblGain1, 2, 5);
            tableLayoutPanel1.Controls.Add(txtGain1, 3, 5);
            tableLayoutPanel1.Controls.Add(lblGain2, 0, 6);
            tableLayoutPanel1.Controls.Add(txtGain2, 1, 6);
            tableLayoutPanel1.Controls.Add(lblGain3, 2, 6);
            tableLayoutPanel1.Controls.Add(txtGain3, 3, 6);
            tableLayoutPanel1.Controls.Add(lblOffsetHeader, 0, 7);
            tableLayoutPanel1.Controls.Add(lblOffset0, 0, 8);
            tableLayoutPanel1.Controls.Add(txtOffset0, 1, 8);
            tableLayoutPanel1.Controls.Add(lblOffset1, 2, 8);
            tableLayoutPanel1.Controls.Add(txtOffset1, 3, 8);
            tableLayoutPanel1.Controls.Add(lblOffset2, 0, 9);
            tableLayoutPanel1.Controls.Add(txtOffset2, 1, 9);
            tableLayoutPanel1.Controls.Add(lblOffset3, 2, 9);
            tableLayoutPanel1.Controls.Add(txtOffset3, 3, 9);
            tableLayoutPanel1.Controls.Add(lblAdcHeader, 0, 10);
            tableLayoutPanel1.Controls.Add(lblVoltageMax, 0, 11);
            tableLayoutPanel1.Controls.Add(txtVoltageMax, 1, 11);
            tableLayoutPanel1.Controls.Add(lblVoltageMin, 2, 11);
            tableLayoutPanel1.Controls.Add(txtVoltageMin, 3, 11);
            tableLayoutPanel1.Controls.Add(lblGainMax, 0, 12);
            tableLayoutPanel1.Controls.Add(txtGainMax, 1, 12);
            tableLayoutPanel1.Controls.Add(lblGainMin, 2, 12);
            tableLayoutPanel1.Controls.Add(txtGainMin, 3, 12);
            tableLayoutPanel1.Controls.Add(lblRmsHeader, 0, 13);
            tableLayoutPanel1.Controls.Add(lblRmsWindow, 2, 13);
            tableLayoutPanel1.Controls.Add(cmd_RmsWindow, 3, 13);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 13;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(800, 540);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblFrequencyHeader
            // 
            lblFrequencyHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(lblFrequencyHeader, 4);
            lblFrequencyHeader.Dock = DockStyle.Fill;
            lblFrequencyHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblFrequencyHeader.ForeColor = Color.White;
            lblFrequencyHeader.Location = new Point(10, 16);
            lblFrequencyHeader.Margin = new Padding(0, 6, 0, 2);
            lblFrequencyHeader.Name = "lblFrequencyHeader";
            lblFrequencyHeader.Size = new Size(780, 22);
            lblFrequencyHeader.TabIndex = 0;
            lblFrequencyHeader.Text = "Frequency";
            lblFrequencyHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSignal0
            // 
            lblSignal0.Anchor = AnchorStyles.Right;
            lblSignal0.AutoSize = true;
            lblSignal0.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblSignal0.Location = new Point(79, 49);
            lblSignal0.Name = "lblSignal0";
            lblSignal0.Size = new Size(123, 18);
            lblSignal0.TabIndex = 1;
            lblSignal0.Text = "Signal Frequency 0";
            // 
            // txtSignal0
            // 
            txtSignal0.Dock = DockStyle.Fill;
            txtSignal0.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtSignal0.Location = new Point(208, 46);
            txtSignal0.Margin = new Padding(3, 6, 8, 6);
            txtSignal0.Name = "txtSignal0";
            txtSignal0.Size = new Size(184, 26);
            txtSignal0.TabIndex = 2;
            // 
            // lblSignal1
            // 
            lblSignal1.Anchor = AnchorStyles.Right;
            lblSignal1.AutoSize = true;
            lblSignal1.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblSignal1.Location = new Point(469, 49);
            lblSignal1.Name = "lblSignal1";
            lblSignal1.Size = new Size(123, 18);
            lblSignal1.TabIndex = 3;
            lblSignal1.Text = "Signal Frequency 1";
            // 
            // txtSignal1
            // 
            txtSignal1.Dock = DockStyle.Fill;
            txtSignal1.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtSignal1.Location = new Point(598, 46);
            txtSignal1.Margin = new Padding(3, 6, 8, 6);
            txtSignal1.Name = "txtSignal1";
            txtSignal1.Size = new Size(184, 26);
            txtSignal1.TabIndex = 4;
            // 
            // lblSignal2
            // 
            lblSignal2.Anchor = AnchorStyles.Right;
            lblSignal2.AutoSize = true;
            lblSignal2.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblSignal2.Location = new Point(79, 86);
            lblSignal2.Name = "lblSignal2";
            lblSignal2.Size = new Size(123, 18);
            lblSignal2.TabIndex = 5;
            lblSignal2.Text = "Signal Frequency 2";
            // 
            // txtSignal2
            // 
            txtSignal2.Dock = DockStyle.Fill;
            txtSignal2.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtSignal2.Location = new Point(208, 83);
            txtSignal2.Margin = new Padding(3, 6, 8, 6);
            txtSignal2.Name = "txtSignal2";
            txtSignal2.Size = new Size(184, 26);
            txtSignal2.TabIndex = 6;
            // 
            // lblSignal3
            // 
            lblSignal3.Anchor = AnchorStyles.Right;
            lblSignal3.AutoSize = true;
            lblSignal3.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblSignal3.Location = new Point(469, 86);
            lblSignal3.Name = "lblSignal3";
            lblSignal3.Size = new Size(123, 18);
            lblSignal3.TabIndex = 7;
            lblSignal3.Text = "Signal Frequency 3";
            // 
            // txtSignal3
            // 
            txtSignal3.Dock = DockStyle.Fill;
            txtSignal3.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtSignal3.Location = new Point(598, 83);
            txtSignal3.Margin = new Padding(3, 6, 8, 6);
            txtSignal3.Name = "txtSignal3";
            txtSignal3.Size = new Size(184, 26);
            txtSignal3.TabIndex = 8;
            // 
            // lblGainHeader
            // 
            lblGainHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(lblGainHeader, 4);
            lblGainHeader.Dock = DockStyle.Fill;
            lblGainHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblGainHeader.ForeColor = Color.White;
            lblGainHeader.Location = new Point(10, 157);
            lblGainHeader.Margin = new Padding(0, 6, 0, 2);
            lblGainHeader.Name = "lblGainHeader";
            lblGainHeader.Size = new Size(780, 22);
            lblGainHeader.TabIndex = 11;
            lblGainHeader.Text = "Gain";
            lblGainHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGain0
            // 
            lblGain0.Anchor = AnchorStyles.Right;
            lblGain0.AutoSize = true;
            lblGain0.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblGain0.Location = new Point(133, 190);
            lblGain0.Name = "lblGain0";
            lblGain0.Size = new Size(69, 18);
            lblGain0.TabIndex = 12;
            lblGain0.Text = "Channel 0";
            // 
            // txtGain0
            // 
            txtGain0.Dock = DockStyle.Fill;
            txtGain0.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtGain0.Location = new Point(208, 187);
            txtGain0.Margin = new Padding(3, 6, 8, 6);
            txtGain0.Name = "txtGain0";
            txtGain0.Size = new Size(184, 26);
            txtGain0.TabIndex = 13;
            // 
            // lblGain1
            // 
            lblGain1.Anchor = AnchorStyles.Right;
            lblGain1.AutoSize = true;
            lblGain1.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblGain1.Location = new Point(523, 190);
            lblGain1.Name = "lblGain1";
            lblGain1.Size = new Size(69, 18);
            lblGain1.TabIndex = 14;
            lblGain1.Text = "Channel 1";
            // 
            // txtGain1
            // 
            txtGain1.Dock = DockStyle.Fill;
            txtGain1.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtGain1.Location = new Point(598, 187);
            txtGain1.Margin = new Padding(3, 6, 8, 6);
            txtGain1.Name = "txtGain1";
            txtGain1.Size = new Size(184, 26);
            txtGain1.TabIndex = 15;
            // 
            // lblGain2
            // 
            lblGain2.Anchor = AnchorStyles.Right;
            lblGain2.AutoSize = true;
            lblGain2.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblGain2.Location = new Point(133, 227);
            lblGain2.Name = "lblGain2";
            lblGain2.Size = new Size(69, 18);
            lblGain2.TabIndex = 16;
            lblGain2.Text = "Channel 2";
            // 
            // txtGain2
            // 
            txtGain2.Dock = DockStyle.Fill;
            txtGain2.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtGain2.Location = new Point(208, 224);
            txtGain2.Margin = new Padding(3, 6, 8, 6);
            txtGain2.Name = "txtGain2";
            txtGain2.Size = new Size(184, 26);
            txtGain2.TabIndex = 17;
            // 
            // lblGain3
            // 
            lblGain3.Anchor = AnchorStyles.Right;
            lblGain3.AutoSize = true;
            lblGain3.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblGain3.Location = new Point(523, 227);
            lblGain3.Name = "lblGain3";
            lblGain3.Size = new Size(69, 18);
            lblGain3.TabIndex = 18;
            lblGain3.Text = "Channel 3";
            // 
            // txtGain3
            // 
            txtGain3.Dock = DockStyle.Fill;
            txtGain3.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtGain3.Location = new Point(598, 224);
            txtGain3.Margin = new Padding(3, 6, 8, 6);
            txtGain3.Name = "txtGain3";
            txtGain3.Size = new Size(184, 26);
            txtGain3.TabIndex = 19;
            // 
            // lblOffsetHeader
            // 
            lblOffsetHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(lblOffsetHeader, 4);
            lblOffsetHeader.Dock = DockStyle.Fill;
            lblOffsetHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblOffsetHeader.ForeColor = Color.White;
            lblOffsetHeader.Location = new Point(10, 261);
            lblOffsetHeader.Margin = new Padding(0, 6, 0, 2);
            lblOffsetHeader.Name = "lblOffsetHeader";
            lblOffsetHeader.Size = new Size(780, 22);
            lblOffsetHeader.TabIndex = 20;
            lblOffsetHeader.Text = "Offset";
            lblOffsetHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOffset0
            // 
            lblOffset0.Anchor = AnchorStyles.Right;
            lblOffset0.AutoSize = true;
            lblOffset0.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblOffset0.Location = new Point(133, 294);
            lblOffset0.Name = "lblOffset0";
            lblOffset0.Size = new Size(69, 18);
            lblOffset0.TabIndex = 21;
            lblOffset0.Text = "Channel 0";
            // 
            // txtOffset0
            // 
            txtOffset0.Dock = DockStyle.Fill;
            txtOffset0.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtOffset0.Location = new Point(208, 291);
            txtOffset0.Margin = new Padding(3, 6, 8, 6);
            txtOffset0.Name = "txtOffset0";
            txtOffset0.Size = new Size(184, 26);
            txtOffset0.TabIndex = 22;
            // 
            // lblOffset1
            // 
            lblOffset1.Anchor = AnchorStyles.Right;
            lblOffset1.AutoSize = true;
            lblOffset1.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblOffset1.Location = new Point(523, 294);
            lblOffset1.Name = "lblOffset1";
            lblOffset1.Size = new Size(69, 18);
            lblOffset1.TabIndex = 23;
            lblOffset1.Text = "Channel 1";
            // 
            // txtOffset1
            // 
            txtOffset1.Dock = DockStyle.Fill;
            txtOffset1.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtOffset1.Location = new Point(598, 291);
            txtOffset1.Margin = new Padding(3, 6, 8, 6);
            txtOffset1.Name = "txtOffset1";
            txtOffset1.Size = new Size(184, 26);
            txtOffset1.TabIndex = 24;
            // 
            // lblOffset2
            // 
            lblOffset2.Anchor = AnchorStyles.Right;
            lblOffset2.AutoSize = true;
            lblOffset2.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblOffset2.Location = new Point(133, 331);
            lblOffset2.Name = "lblOffset2";
            lblOffset2.Size = new Size(69, 18);
            lblOffset2.TabIndex = 25;
            lblOffset2.Text = "Channel 2";
            // 
            // txtOffset2
            // 
            txtOffset2.Dock = DockStyle.Fill;
            txtOffset2.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtOffset2.Location = new Point(208, 328);
            txtOffset2.Margin = new Padding(3, 6, 8, 6);
            txtOffset2.Name = "txtOffset2";
            txtOffset2.Size = new Size(184, 26);
            txtOffset2.TabIndex = 26;
            // 
            // lblOffset3
            // 
            lblOffset3.Anchor = AnchorStyles.Right;
            lblOffset3.AutoSize = true;
            lblOffset3.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblOffset3.Location = new Point(523, 331);
            lblOffset3.Name = "lblOffset3";
            lblOffset3.Size = new Size(69, 18);
            lblOffset3.TabIndex = 27;
            lblOffset3.Text = "Channel 3";
            // 
            // txtOffset3
            // 
            txtOffset3.Dock = DockStyle.Fill;
            txtOffset3.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtOffset3.Location = new Point(598, 328);
            txtOffset3.Margin = new Padding(3, 6, 8, 6);
            txtOffset3.Name = "txtOffset3";
            txtOffset3.Size = new Size(184, 26);
            txtOffset3.TabIndex = 28;
            // 
            // lblAdcHeader
            // 
            lblAdcHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(lblAdcHeader, 4);
            lblAdcHeader.Dock = DockStyle.Fill;
            lblAdcHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblAdcHeader.ForeColor = Color.White;
            lblAdcHeader.Location = new Point(10, 365);
            lblAdcHeader.Margin = new Padding(0, 6, 0, 2);
            lblAdcHeader.Name = "lblAdcHeader";
            lblAdcHeader.Size = new Size(780, 22);
            lblAdcHeader.TabIndex = 29;
            lblAdcHeader.Text = "ADC Pro";
            lblAdcHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVoltageMax
            // 
            lblVoltageMax.Anchor = AnchorStyles.Right;
            lblVoltageMax.AutoSize = true;
            lblVoltageMax.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblVoltageMax.Location = new Point(117, 398);
            lblVoltageMax.Name = "lblVoltageMax";
            lblVoltageMax.Size = new Size(85, 18);
            lblVoltageMax.TabIndex = 30;
            lblVoltageMax.Text = "Voltage Max";
            // 
            // txtVoltageMax
            // 
            txtVoltageMax.Dock = DockStyle.Fill;
            txtVoltageMax.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtVoltageMax.Location = new Point(208, 395);
            txtVoltageMax.Margin = new Padding(3, 6, 8, 6);
            txtVoltageMax.Name = "txtVoltageMax";
            txtVoltageMax.Size = new Size(184, 26);
            txtVoltageMax.TabIndex = 31;
            // 
            // lblVoltageMin
            // 
            lblVoltageMin.Anchor = AnchorStyles.Right;
            lblVoltageMin.AutoSize = true;
            lblVoltageMin.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblVoltageMin.Location = new Point(509, 398);
            lblVoltageMin.Name = "lblVoltageMin";
            lblVoltageMin.Size = new Size(83, 18);
            lblVoltageMin.TabIndex = 32;
            lblVoltageMin.Text = "Voltage Min";
            // 
            // txtVoltageMin
            // 
            txtVoltageMin.Dock = DockStyle.Fill;
            txtVoltageMin.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtVoltageMin.Location = new Point(598, 395);
            txtVoltageMin.Margin = new Padding(3, 6, 8, 6);
            txtVoltageMin.Name = "txtVoltageMin";
            txtVoltageMin.Size = new Size(184, 26);
            txtVoltageMin.TabIndex = 33;
            // 
            // lblGainMax
            // 
            lblGainMax.Anchor = AnchorStyles.Right;
            lblGainMax.AutoSize = true;
            lblGainMax.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblGainMax.Location = new Point(135, 435);
            lblGainMax.Name = "lblGainMax";
            lblGainMax.Size = new Size(67, 18);
            lblGainMax.TabIndex = 34;
            lblGainMax.Text = "Gain Max";
            // 
            // txtGainMax
            // 
            txtGainMax.Dock = DockStyle.Fill;
            txtGainMax.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtGainMax.Location = new Point(208, 432);
            txtGainMax.Margin = new Padding(3, 6, 8, 6);
            txtGainMax.Name = "txtGainMax";
            txtGainMax.Size = new Size(184, 26);
            txtGainMax.TabIndex = 35;
            // 
            // lblGainMin
            // 
            lblGainMin.Anchor = AnchorStyles.Right;
            lblGainMin.AutoSize = true;
            lblGainMin.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblGainMin.Location = new Point(527, 435);
            lblGainMin.Name = "lblGainMin";
            lblGainMin.Size = new Size(65, 18);
            lblGainMin.TabIndex = 36;
            lblGainMin.Text = "Gain Min";
            // 
            // txtGainMin
            // 
            txtGainMin.Dock = DockStyle.Fill;
            txtGainMin.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            txtGainMin.Location = new Point(598, 432);
            txtGainMin.Margin = new Padding(3, 6, 8, 6);
            txtGainMin.Name = "txtGainMin";
            txtGainMin.Size = new Size(184, 26);
            txtGainMin.TabIndex = 37;
            // 
            // lblRmsHeader
            // 
            lblRmsHeader.BackColor = Color.SteelBlue;
            tableLayoutPanel1.SetColumnSpan(lblRmsHeader, 4);
            lblRmsHeader.Dock = DockStyle.Fill;
            lblRmsHeader.Font = new Font("Calibri", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblRmsHeader.ForeColor = Color.White;
            lblRmsHeader.Location = new Point(10, 469);
            lblRmsHeader.Margin = new Padding(0, 6, 0, 2);
            lblRmsHeader.Name = "lblRmsHeader";
            lblRmsHeader.Size = new Size(780, 29);
            lblRmsHeader.TabIndex = 29;
            lblRmsHeader.Text = "RMS Calculations";
            lblRmsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRmsWindow
            // 
            lblRmsWindow.Anchor = AnchorStyles.Right;
            lblRmsWindow.AutoSize = true;
            lblRmsWindow.Font = new Font("Calibri", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblRmsWindow.Location = new Point(110, 506);
            lblRmsWindow.Name = "lblRmsWindow";
            lblRmsWindow.Size = new Size(92, 18);
            lblRmsWindow.TabIndex = 40;
            lblRmsWindow.Text = "RMS Window";
            // 
            // cmd_RmsWindow
            // 
            cmd_RmsWindow.Dock = DockStyle.Fill;
            cmd_RmsWindow.DropDownStyle = ComboBoxStyle.DropDownList;
            cmd_RmsWindow.Font = new Font("Calibri", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cmd_RmsWindow.Items.AddRange(new object[] { "RMS", "Window" });
            cmd_RmsWindow.Location = new Point(208, 506);
            cmd_RmsWindow.Margin = new Padding(3, 6, 8, 6);
            cmd_RmsWindow.Name = "cmd_RmsWindow";
            cmd_RmsWindow.Size = new Size(184, 26);
            cmd_RmsWindow.TabIndex = 41;
            // 
            // ADC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            Controls.Add(tableLayoutPanel1);
            Name = "ADC";
            Size = new Size(800, 540);
            Load += Adc_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;

        private Label lblFrequencyHeader;
        private Label lblGainHeader;
        private Label lblOffsetHeader;
        private Label lblAdcHeader;
        private Label lblRmsHeader;

        private Label lblSignal0;
        private TextBox txtSignal0;
        private Label lblSignal1; 
        private TextBox txtSignal1;
        private Label lblSignal2; 
        private TextBox txtSignal2;
        private Label lblSignal3;
        private TextBox txtSignal3;

        private Label lblGain0; 
        private TextBox txtGain0;
        private Label lblGain1;
        private TextBox txtGain1;
        private Label lblGain2;
        private TextBox txtGain2;
        private Label lblGain3;
        private TextBox txtGain3;

        private Label lblOffset0; 
        private TextBox txtOffset0;
        private Label lblOffset1;
        private TextBox txtOffset1;
        private Label lblOffset2;
        private TextBox txtOffset2;
        private Label lblOffset3; 
        private TextBox txtOffset3;

        private Label lblVoltageMax; 
        private TextBox txtVoltageMax;
        private Label lblVoltageMin;
        private TextBox txtVoltageMin;
        private Label lblGainMax; 
        private TextBox txtGainMax;
        private Label lblGainMin; 
        private TextBox txtGainMin;

        private Label lblRmsWindow; 
        private ComboBox cmd_RmsWindow;
    }
}