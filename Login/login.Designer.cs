namespace Device_Config_Tool.Login
{
    partial class login
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            splitContainer1 = new SplitContainer();
            panel5 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            btn_Signin = new Button();
            panel4 = new Panel();
            splitContainer2 = new SplitContainer();
            tableLayoutPanel2 = new TableLayoutPanel();
            lbl_UserName = new Label();
            lbl_Password = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            edit_Username = new TextBox();
            edit_Password = new TextBox();
            panel3 = new Panel();
            panel2 = new Panel();
            labelLoading = new Label();
            labelLoading.Name = "labelLoading";
            labelLoading.Text = "LOADING...";
            labelLoading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelLoading.ForeColor = Color.FromArgb(0, 102, 153);
            labelLoading.AutoSize = true;
            labelLoading.Location = new Point(10, 8);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            //
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(splitContainer1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(431, 339);
            panel1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panel5);
            splitContainer1.Panel2.Controls.Add(panel4);
            splitContainer1.Panel2.Controls.Add(panel3);
            splitContainer1.Panel2.Controls.Add(panel2);
            splitContainer1.Size = new Size(431, 339);
            splitContainer1.SplitterDistance = 95;
            splitContainer1.SplitterWidth = 1;
            splitContainer1.TabIndex = 0;
            splitContainer1.TabStop = false;
            // 
            // panel5
            // 
            panel5.Controls.Add(tableLayoutPanel3);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(0, 213);
            panel5.Name = "panel5";
            panel5.Size = new Size(431, 44);
            panel5.TabIndex = 3;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 4;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.99304F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.73782F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.67517F));
            tableLayoutPanel3.Controls.Add(btn_Signin, 2, 0);
            tableLayoutPanel3.Dock = DockStyle.Top;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(431, 37);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // btn_Signin
            // 
            btn_Signin.Dock = DockStyle.Fill;
            btn_Signin.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Signin.Location = new Point(165, 3);
            btn_Signin.Name = "btn_Signin";
            btn_Signin.Size = new Size(91, 31);
            btn_Signin.TabIndex = 0;
            btn_Signin.Text = "Login";
            btn_Signin.UseVisualStyleBackColor = true;
            btn_Signin.Click += btn_Signin_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(splitContainer2);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 113);
            panel4.Name = "panel4";
            panel4.Size = new Size(431, 100);
            panel4.TabIndex = 2;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(tableLayoutPanel2);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer2.Size = new Size(431, 100);
            splitContainer2.SplitterDistance = 138;
            splitContainer2.SplitterWidth = 1;
            splitContainer2.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.4601765F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75.53982F));
            tableLayoutPanel2.Controls.Add(lbl_UserName, 1, 0);
            tableLayoutPanel2.Controls.Add(lbl_Password, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 51F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 49F));
            tableLayoutPanel2.Size = new Size(138, 100);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // lbl_UserName
            // 
            lbl_UserName.AutoSize = true;
            lbl_UserName.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_UserName.Location = new Point(36, 3);
            lbl_UserName.Margin = new Padding(3);
            lbl_UserName.Name = "lbl_UserName";
            lbl_UserName.Size = new Size(85, 18);
            lbl_UserName.TabIndex = 0;
            lbl_UserName.Text = "Username";
            // 
            // lbl_Password
            // 
            lbl_Password.AutoSize = true;
            lbl_Password.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_Password.Location = new Point(36, 54);
            lbl_Password.Margin = new Padding(3);
            lbl_Password.Name = "lbl_Password";
            lbl_Password.Size = new Size(83, 18);
            lbl_Password.TabIndex = 1;
            lbl_Password.Text = "Password";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.244648F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.755352F));
            tableLayoutPanel1.Controls.Add(edit_Username, 0, 0);
            tableLayoutPanel1.Controls.Add(edit_Password, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(292, 100);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // edit_Username
            // 
            edit_Username.Dock = DockStyle.Top;
            edit_Username.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Username.Location = new Point(3, 3);
            edit_Username.Name = "edit_Username";
            edit_Username.Size = new Size(169, 24);
            edit_Username.TabIndex = 0;
            edit_Username.TabStop = false;
            // 
            // edit_Password
            // 
            edit_Password.Dock = DockStyle.Top;
            edit_Password.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            edit_Password.Location = new Point(3, 53);
            edit_Password.Name = "edit_Password";
            edit_Password.Size = new Size(169, 24);
            edit_Password.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 95);
            panel3.Name = "panel3";
            panel3.Size = new Size(431, 18);
            panel3.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.BackgroundImage = Properties.Resources.Elpis_Logo_high_resolution;
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.RightToLeft = RightToLeft.Yes;
            panel2.Size = new Size(431, 95);
            panel2.TabIndex = 0;
            // Remove duplicate/old panelProgressBar instantiation and addition
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "login";
            Size = new Size(431, 339);
            panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private SplitContainer splitContainer1;
        private Panel panel3;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lbl_UserName;
        private Label lbl_Password;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox edit_Username;
        private TextBox edit_Password;
        private Panel panel2;
        private Panel panel4;
        private SplitContainer splitContainer2;
        private Panel panel5;
        private TableLayoutPanel tableLayoutPanel3;
        private Button btn_Signin;
        //private ProgressBar progressBarLogin;
        //private Panel panelProgressBar;
        //private Label labelProgressPercent;
        private Label labelLoading;
    }
}
