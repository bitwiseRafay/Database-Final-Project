namespace HR_management_system
{
    partial class frmDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            pnlHeader = new Panel();
            pictureBox7 = new PictureBox();
            lblTitle = new Label();
            lblsubtitle = new Label();
            btnEmployees = new Button();
            btnPayroll = new Button();
            btnAttendence = new Button();
            btnLeave = new Button();
            btnPerformance = new Button();
            btnRecruitment = new Button();
            pnlFooter = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pnlWelcome = new Panel();
            pnlEngineer = new Panel();
            lblEngineer = new Label();
            lblDB = new Label();
            lblNoraiz = new Label();
            lblRafay = new Label();
            lblModule = new Label();
            lblDesc = new Label();
            pictureBox8 = new PictureBox();
            lblWelcome = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            pnlWelcome.SuspendLayout();
            pnlEngineer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(27, 58, 92);
            pnlHeader.Controls.Add(pictureBox7);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1178, 100);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += panel1_Paint;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.Transparent;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(21, 36);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(44, 43);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 1;
            pictureBox7.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(60, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(752, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Human Resource Management System";
            // 
            // lblsubtitle
            // 
            lblsubtitle.AutoSize = true;
            lblsubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblsubtitle.ForeColor = Color.FromArgb(90, 106, 122);
            lblsubtitle.Location = new Point(21, 122);
            lblsubtitle.Name = "lblsubtitle";
            lblsubtitle.Size = new Size(714, 30);
            lblsubtitle.TabIndex = 1;
            lblsubtitle.Text = "University of Engineering and Technology , Lahore - DBMS Course Project";
            // 
            // btnEmployees
            // 
            btnEmployees.BackColor = Color.FromArgb(27, 58, 92);
            btnEmployees.Cursor = Cursors.Hand;
            btnEmployees.FlatAppearance.BorderSize = 0;
            btnEmployees.FlatStyle = FlatStyle.Flat;
            btnEmployees.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployees.ForeColor = Color.White;
            btnEmployees.Location = new Point(94, 249);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(280, 110);
            btnEmployees.TabIndex = 2;
            btnEmployees.Text = " Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.MouseEnter += btnEmployees_MouseEnter;
            btnEmployees.MouseLeave += btnEmployees_MouseLeave;
            // 
            // btnPayroll
            // 
            btnPayroll.BackColor = Color.FromArgb(27, 58, 92);
            btnPayroll.Cursor = Cursors.Hand;
            btnPayroll.FlatAppearance.BorderSize = 0;
            btnPayroll.FlatStyle = FlatStyle.Flat;
            btnPayroll.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayroll.ForeColor = Color.White;
            btnPayroll.Location = new Point(438, 249);
            btnPayroll.Name = "btnPayroll";
            btnPayroll.Size = new Size(280, 110);
            btnPayroll.TabIndex = 3;
            btnPayroll.Text = "PayRoll";
            btnPayroll.UseVisualStyleBackColor = false;
            btnPayroll.MouseEnter += btnPayroll_MouseEnter;
            btnPayroll.MouseLeave += btnPayroll_MouseLeave;
            // 
            // btnAttendence
            // 
            btnAttendence.BackColor = Color.FromArgb(27, 58, 92);
            btnAttendence.Cursor = Cursors.Hand;
            btnAttendence.FlatAppearance.BorderSize = 0;
            btnAttendence.FlatStyle = FlatStyle.Flat;
            btnAttendence.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttendence.ForeColor = Color.White;
            btnAttendence.Location = new Point(771, 249);
            btnAttendence.Name = "btnAttendence";
            btnAttendence.Size = new Size(280, 110);
            btnAttendence.TabIndex = 4;
            btnAttendence.Text = "Attendence";
            btnAttendence.UseVisualStyleBackColor = false;
            btnAttendence.MouseEnter += btnAttendence_MouseEnter;
            btnAttendence.MouseLeave += btnAttendence_MouseLeave;
            // 
            // btnLeave
            // 
            btnLeave.BackColor = Color.FromArgb(27, 58, 92);
            btnLeave.Cursor = Cursors.Hand;
            btnLeave.FlatAppearance.BorderSize = 0;
            btnLeave.FlatStyle = FlatStyle.Flat;
            btnLeave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLeave.ForeColor = Color.White;
            btnLeave.Location = new Point(94, 374);
            btnLeave.Name = "btnLeave";
            btnLeave.Size = new Size(280, 110);
            btnLeave.TabIndex = 5;
            btnLeave.Text = "Leave";
            btnLeave.UseVisualStyleBackColor = false;
            btnLeave.MouseEnter += btnLeave_MouseEnter;
            btnLeave.MouseLeave += btnLeave_MouseLeave;
            // 
            // btnPerformance
            // 
            btnPerformance.BackColor = Color.FromArgb(27, 58, 92);
            btnPerformance.Cursor = Cursors.Hand;
            btnPerformance.FlatAppearance.BorderSize = 0;
            btnPerformance.FlatStyle = FlatStyle.Flat;
            btnPerformance.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPerformance.ForeColor = Color.White;
            btnPerformance.Location = new Point(438, 374);
            btnPerformance.Name = "btnPerformance";
            btnPerformance.Size = new Size(280, 110);
            btnPerformance.TabIndex = 6;
            btnPerformance.Text = "Performance";
            btnPerformance.UseVisualStyleBackColor = false;
            btnPerformance.Click += btnPerformance_Click;
            btnPerformance.MouseEnter += btnPerformance_MouseEnter;
            btnPerformance.MouseLeave += btnPerformance_MouseLeave;
            // 
            // btnRecruitment
            // 
            btnRecruitment.BackColor = Color.FromArgb(27, 58, 92);
            btnRecruitment.Cursor = Cursors.Hand;
            btnRecruitment.FlatAppearance.BorderSize = 0;
            btnRecruitment.FlatStyle = FlatStyle.Flat;
            btnRecruitment.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecruitment.ForeColor = Color.White;
            btnRecruitment.Location = new Point(771, 374);
            btnRecruitment.Name = "btnRecruitment";
            btnRecruitment.Size = new Size(280, 110);
            btnRecruitment.TabIndex = 7;
            btnRecruitment.Text = "Recruitment";
            btnRecruitment.UseVisualStyleBackColor = false;
            btnRecruitment.MouseEnter += btnRecruitment_MouseEnter;
            btnRecruitment.MouseLeave += btnRecruitment_MouseLeave;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(27, 58, 92);
            pnlFooter.Controls.Add(label1);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 710);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1178, 84);
            pnlFooter.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(222, 24);
            label1.Name = "label1";
            label1.Size = new Size(747, 75);
            label1.TabIndex = 0;
            label1.Text = "Noraiz Khan And Abdul Rafay | Section E | University of Engineering and Techonology, Lahore\r\n\r\n ";
            label1.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(27, 58, 92);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(135, 293);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 31);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(27, 58, 92);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(464, 293);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(38, 31);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(27, 58, 92);
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(464, 420);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(33, 29);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(27, 58, 92);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(135, 420);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(37, 29);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(27, 58, 92);
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(785, 293);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(45, 31);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 13;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.FromArgb(27, 58, 92);
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(785, 420);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(39, 29);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 14;
            pictureBox6.TabStop = false;
            // 
            // pnlWelcome
            // 
            pnlWelcome.BackColor = Color.White;
            pnlWelcome.BorderStyle = BorderStyle.FixedSingle;
            pnlWelcome.Controls.Add(pnlEngineer);
            pnlWelcome.Controls.Add(lblModule);
            pnlWelcome.Controls.Add(lblDesc);
            pnlWelcome.Controls.Add(pictureBox8);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(94, 537);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1047, 156);
            pnlWelcome.TabIndex = 15;
            // 
            // pnlEngineer
            // 
            pnlEngineer.BackColor = Color.FromArgb(235, 242, 250);
            pnlEngineer.BorderStyle = BorderStyle.FixedSingle;
            pnlEngineer.Controls.Add(lblEngineer);
            pnlEngineer.Controls.Add(lblDB);
            pnlEngineer.Controls.Add(lblNoraiz);
            pnlEngineer.Controls.Add(lblRafay);
            pnlEngineer.Location = new Point(784, 9);
            pnlEngineer.Name = "pnlEngineer";
            pnlEngineer.Size = new Size(241, 131);
            pnlEngineer.TabIndex = 4;
            // 
            // lblEngineer
            // 
            lblEngineer.AutoSize = true;
            lblEngineer.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEngineer.ForeColor = Color.FromArgb(27, 58, 92);
            lblEngineer.Location = new Point(27, 16);
            lblEngineer.Name = "lblEngineer";
            lblEngineer.Size = new Size(195, 28);
            lblEngineer.TabIndex = 0;
            lblEngineer.Text = "Software Engineers";
            // 
            // lblDB
            // 
            lblDB.AutoSize = true;
            lblDB.Location = new Point(30, 94);
            lblDB.Name = "lblDB";
            lblDB.Size = new Size(183, 25);
            lblDB.TabIndex = 19;
            lblDB.Text = "Database final Project";
            // 
            // lblNoraiz
            // 
            lblNoraiz.AutoSize = true;
            lblNoraiz.Location = new Point(27, 44);
            lblNoraiz.Name = "lblNoraiz";
            lblNoraiz.Size = new Size(193, 25);
            lblNoraiz.TabIndex = 16;
            lblNoraiz.Text = "Noraiz Khan | Section E";
            // 
            // lblRafay
            // 
            lblRafay.AutoSize = true;
            lblRafay.Location = new Point(27, 69);
            lblRafay.Name = "lblRafay";
            lblRafay.Size = new Size(195, 25);
            lblRafay.TabIndex = 17;
            lblRafay.Text = "Abdul Rafay | Section E";
            // 
            // lblModule
            // 
            lblModule.AutoSize = true;
            lblModule.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblModule.ForeColor = Color.FromArgb(136, 153, 170);
            lblModule.Location = new Point(20, 129);
            lblModule.Name = "lblModule";
            lblModule.Size = new Size(304, 25);
            lblModule.TabIndex = 3;
            lblModule.Text = "Select a module above to get started.";
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.ForeColor = Color.FromArgb(90, 106, 122);
            lblDesc.Location = new Point(20, 39);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(671, 125);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "This system manages the complete lifecycle of employees — from recruitment and \r\nonboarding to payroll, attendance, performance reviews, training, and \r\ndocument management.\r\n\r\n\r\n";
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(20, 9);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(48, 30);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 1;
            pictureBox8.TabStop = false;
            pictureBox8.Click += pictureBox8_Click_1;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(27, 58, 92);
            lblWelcome.Location = new Point(65, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(185, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome HRMS";
            lblWelcome.MouseEnter += lblWelcome_MouseEnter;
            lblWelcome.MouseLeave += lblWelcome_MouseLeave;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(1178, 794);
            Controls.Add(pnlWelcome);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(pnlFooter);
            Controls.Add(btnRecruitment);
            Controls.Add(btnPerformance);
            Controls.Add(btnLeave);
            Controls.Add(btnAttendence);
            Controls.Add(btnPayroll);
            Controls.Add(btnEmployees);
            Controls.Add(lblsubtitle);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HRMS";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            pnlEngineer.ResumeLayout(false);
            pnlEngineer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblsubtitle;
        private Button btnEmployees;
        private Button btnPayroll;
        private Button btnAttendence;
        private Button btnLeave;
        private Button btnPerformance;
        private Button btnRecruitment;
        private Panel pnlFooter;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Panel pnlWelcome;
        private Label lblWelcome;
        private PictureBox pictureBox8;
        private Label lblDesc;
        private Label lblModule;
        private Panel pnlEngineer;
        private Label lblEngineer;
        private Label lblDB;
        private Label lblNoraiz;
        private Label lblRafay;
    }
}
