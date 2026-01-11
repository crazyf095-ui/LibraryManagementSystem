namespace LibraryManagementSystem
{
    partial class frmMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.pnlLMS = new System.Windows.Forms.Panel();
            this.lblLMS = new System.Windows.Forms.Label();
            this.lblExit = new System.Windows.Forms.Label();
            this.pnlAdmin = new System.Windows.Forms.Panel();
            this.lblLog_out = new System.Windows.Forms.Label();
            this.btnLog_out = new System.Windows.Forms.Button();
            this.btnInqury_Process = new System.Windows.Forms.Button();
            this.btnAdd_Books = new System.Windows.Forms.Button();
            this.btnReturn_Process = new System.Windows.Forms.Button();
            this.btnResevation = new System.Windows.Forms.Button();
            this.btnLoan_Process = new System.Windows.Forms.Button();
            this.btnIssue_Books = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblAdmin_Welcome = new System.Windows.Forms.Label();
            this.picBoxAdmin = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dashboard1 = new LibraryManagementSystem.Dashboard();
            this.addBooks1 = new LibraryManagementSystem.AddBooks();
            this.issueBooks1 = new LibraryManagementSystem.IssueBooks();
            this.returnBooks1 = new LibraryManagementSystem.ReturnBooks();
            this.inquryProcess1 = new LibraryManagementSystem.InquryProcess();
            this.resevation1 = new LibraryManagementSystem.Resevation();
            this.loanProcess1 = new LibraryManagementSystem.LoanProcess();
            this.pnlLMS.SuspendLayout();
            this.pnlAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxAdmin)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLMS
            // 
            this.pnlLMS.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pnlLMS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLMS.Controls.Add(this.lblLMS);
            this.pnlLMS.Controls.Add(this.lblExit);
            this.pnlLMS.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLMS.Location = new System.Drawing.Point(0, 0);
            this.pnlLMS.Name = "pnlLMS";
            this.pnlLMS.Size = new System.Drawing.Size(1109, 35);
            this.pnlLMS.TabIndex = 0;
            // 
            // lblLMS
            // 
            this.lblLMS.AutoSize = true;
            this.lblLMS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLMS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLMS.Font = new System.Drawing.Font("Sitka Small", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLMS.ForeColor = System.Drawing.Color.White;
            this.lblLMS.Location = new System.Drawing.Point(12, 3);
            this.lblLMS.Name = "lblLMS";
            this.lblLMS.Size = new System.Drawing.Size(304, 28);
            this.lblLMS.TabIndex = 1;
            this.lblLMS.Text = "Library Management System";
            // 
            // lblExit
            // 
            this.lblExit.AutoSize = true;
            this.lblExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblExit.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExit.ForeColor = System.Drawing.Color.White;
            this.lblExit.Location = new System.Drawing.Point(1076, 9);
            this.lblExit.Name = "lblExit";
            this.lblExit.Size = new System.Drawing.Size(21, 20);
            this.lblExit.TabIndex = 1;
            this.lblExit.Text = "X";
            this.lblExit.Click += new System.EventHandler(this.lblExit_Click);
            // 
            // pnlAdmin
            // 
            this.pnlAdmin.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pnlAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdmin.Controls.Add(this.lblLog_out);
            this.pnlAdmin.Controls.Add(this.btnLog_out);
            this.pnlAdmin.Controls.Add(this.btnInqury_Process);
            this.pnlAdmin.Controls.Add(this.btnAdd_Books);
            this.pnlAdmin.Controls.Add(this.btnReturn_Process);
            this.pnlAdmin.Controls.Add(this.btnResevation);
            this.pnlAdmin.Controls.Add(this.btnLoan_Process);
            this.pnlAdmin.Controls.Add(this.btnIssue_Books);
            this.pnlAdmin.Controls.Add(this.btnDashboard);
            this.pnlAdmin.Controls.Add(this.lblAdmin_Welcome);
            this.pnlAdmin.Controls.Add(this.picBoxAdmin);
            this.pnlAdmin.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlAdmin.Location = new System.Drawing.Point(0, 35);
            this.pnlAdmin.Name = "pnlAdmin";
            this.pnlAdmin.Size = new System.Drawing.Size(234, 705);
            this.pnlAdmin.TabIndex = 1;
            this.pnlAdmin.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAdmin_Paint);
            // 
            // lblLog_out
            // 
            this.lblLog_out.AutoSize = true;
            this.lblLog_out.Font = new System.Drawing.Font("Sitka Small", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLog_out.ForeColor = System.Drawing.Color.White;
            this.lblLog_out.Location = new System.Drawing.Point(44, 679);
            this.lblLog_out.Name = "lblLog_out";
            this.lblLog_out.Size = new System.Drawing.Size(48, 16);
            this.lblLog_out.TabIndex = 13;
            this.lblLog_out.Text = "Log out";
            // 
            // btnLog_out
            // 
            this.btnLog_out.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLog_out.BackgroundImage")));
            this.btnLog_out.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnLog_out.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLog_out.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnLog_out.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnLog_out.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLog_out.Font = new System.Drawing.Font("Sitka Small", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLog_out.ForeColor = System.Drawing.Color.White;
            this.btnLog_out.Location = new System.Drawing.Point(12, 660);
            this.btnLog_out.Name = "btnLog_out";
            this.btnLog_out.Size = new System.Drawing.Size(35, 35);
            this.btnLog_out.TabIndex = 12;
            this.btnLog_out.UseVisualStyleBackColor = true;
            this.btnLog_out.Click += new System.EventHandler(this.btnLog_out_Click);
            // 
            // btnInqury_Process
            // 
            this.btnInqury_Process.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnInqury_Process.BackgroundImage")));
            this.btnInqury_Process.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnInqury_Process.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInqury_Process.FlatAppearance.BorderSize = 2;
            this.btnInqury_Process.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnInqury_Process.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnInqury_Process.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInqury_Process.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInqury_Process.ForeColor = System.Drawing.Color.White;
            this.btnInqury_Process.Location = new System.Drawing.Point(17, 596);
            this.btnInqury_Process.Name = "btnInqury_Process";
            this.btnInqury_Process.Size = new System.Drawing.Size(200, 45);
            this.btnInqury_Process.TabIndex = 11;
            this.btnInqury_Process.Text = "INQURY PROCESS";
            this.btnInqury_Process.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnInqury_Process.UseVisualStyleBackColor = true;
            this.btnInqury_Process.Click += new System.EventHandler(this.btnInqury_Process_Click);
            // 
            // btnAdd_Books
            // 
            this.btnAdd_Books.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAdd_Books.BackgroundImage")));
            this.btnAdd_Books.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnAdd_Books.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd_Books.FlatAppearance.BorderSize = 2;
            this.btnAdd_Books.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnAdd_Books.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnAdd_Books.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd_Books.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd_Books.ForeColor = System.Drawing.Color.White;
            this.btnAdd_Books.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd_Books.ImageKey = "(none)";
            this.btnAdd_Books.Location = new System.Drawing.Point(17, 248);
            this.btnAdd_Books.Name = "btnAdd_Books";
            this.btnAdd_Books.Size = new System.Drawing.Size(200, 45);
            this.btnAdd_Books.TabIndex = 5;
            this.btnAdd_Books.Text = "ADD BOOK";
            this.btnAdd_Books.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdd_Books.UseVisualStyleBackColor = true;
            this.btnAdd_Books.Click += new System.EventHandler(this.btnAdd_Books_Click_1);
            // 
            // btnReturn_Process
            // 
            this.btnReturn_Process.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnReturn_Process.BackgroundImage")));
            this.btnReturn_Process.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnReturn_Process.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn_Process.FlatAppearance.BorderSize = 2;
            this.btnReturn_Process.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnReturn_Process.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnReturn_Process.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn_Process.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn_Process.ForeColor = System.Drawing.Color.White;
            this.btnReturn_Process.Location = new System.Drawing.Point(17, 457);
            this.btnReturn_Process.Name = "btnReturn_Process";
            this.btnReturn_Process.Size = new System.Drawing.Size(200, 45);
            this.btnReturn_Process.TabIndex = 10;
            this.btnReturn_Process.Text = "RETURN PROCESS";
            this.btnReturn_Process.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReturn_Process.UseVisualStyleBackColor = true;
            this.btnReturn_Process.Click += new System.EventHandler(this.btnReturn_Process_Click);
            // 
            // btnResevation
            // 
            this.btnResevation.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnResevation.BackgroundImage")));
            this.btnResevation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnResevation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResevation.FlatAppearance.BorderSize = 2;
            this.btnResevation.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnResevation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnResevation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResevation.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResevation.ForeColor = System.Drawing.Color.White;
            this.btnResevation.Location = new System.Drawing.Point(17, 386);
            this.btnResevation.Name = "btnResevation";
            this.btnResevation.Size = new System.Drawing.Size(200, 45);
            this.btnResevation.TabIndex = 9;
            this.btnResevation.Text = "RESEVATION";
            this.btnResevation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnResevation.UseVisualStyleBackColor = true;
            this.btnResevation.Click += new System.EventHandler(this.btnResevation_Click);
            // 
            // btnLoan_Process
            // 
            this.btnLoan_Process.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLoan_Process.BackgroundImage")));
            this.btnLoan_Process.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnLoan_Process.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoan_Process.FlatAppearance.BorderSize = 2;
            this.btnLoan_Process.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnLoan_Process.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnLoan_Process.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoan_Process.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoan_Process.ForeColor = System.Drawing.Color.White;
            this.btnLoan_Process.Location = new System.Drawing.Point(17, 528);
            this.btnLoan_Process.Name = "btnLoan_Process";
            this.btnLoan_Process.Size = new System.Drawing.Size(200, 45);
            this.btnLoan_Process.TabIndex = 8;
            this.btnLoan_Process.Text = "LOAN PROCESS";
            this.btnLoan_Process.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLoan_Process.UseVisualStyleBackColor = true;
            this.btnLoan_Process.Click += new System.EventHandler(this.btnLoan_Process_Click);
            // 
            // btnIssue_Books
            // 
            this.btnIssue_Books.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnIssue_Books.BackgroundImage")));
            this.btnIssue_Books.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnIssue_Books.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssue_Books.FlatAppearance.BorderSize = 2;
            this.btnIssue_Books.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnIssue_Books.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnIssue_Books.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue_Books.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssue_Books.ForeColor = System.Drawing.Color.White;
            this.btnIssue_Books.Location = new System.Drawing.Point(17, 317);
            this.btnIssue_Books.Name = "btnIssue_Books";
            this.btnIssue_Books.Size = new System.Drawing.Size(200, 45);
            this.btnIssue_Books.TabIndex = 6;
            this.btnIssue_Books.Text = "ISSUE BOOKS";
            this.btnIssue_Books.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnIssue_Books.UseVisualStyleBackColor = true;
            this.btnIssue_Books.Click += new System.EventHandler(this.btnIssue_Books_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 2;
            this.btnDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateGray;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new System.Drawing.Point(17, 156);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(200, 64);
            this.btnDashboard.TabIndex = 4;
            this.btnDashboard.Text = "DASHBOARD";
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // lblAdmin_Welcome
            // 
            this.lblAdmin_Welcome.AutoSize = true;
            this.lblAdmin_Welcome.Font = new System.Drawing.Font("Sitka Small", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmin_Welcome.ForeColor = System.Drawing.Color.White;
            this.lblAdmin_Welcome.Location = new System.Drawing.Point(30, 116);
            this.lblAdmin_Welcome.Name = "lblAdmin_Welcome";
            this.lblAdmin_Welcome.Size = new System.Drawing.Size(156, 25);
            this.lblAdmin_Welcome.TabIndex = 3;
            this.lblAdmin_Welcome.Text = "Welcome Admin";
            // 
            // picBoxAdmin
            // 
            this.picBoxAdmin.Image = ((System.Drawing.Image)(resources.GetObject("picBoxAdmin.Image")));
            this.picBoxAdmin.InitialImage = null;
            this.picBoxAdmin.Location = new System.Drawing.Point(59, 5);
            this.picBoxAdmin.Name = "picBoxAdmin";
            this.picBoxAdmin.Size = new System.Drawing.Size(100, 108);
            this.picBoxAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBoxAdmin.TabIndex = 2;
            this.picBoxAdmin.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dashboard1);
            this.panel1.Controls.Add(this.loanProcess1);
            this.panel1.Controls.Add(this.resevation1);
            this.panel1.Controls.Add(this.inquryProcess1);
            this.panel1.Controls.Add(this.addBooks1);
            this.panel1.Controls.Add(this.issueBooks1);
            this.panel1.Controls.Add(this.returnBooks1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(234, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(875, 705);
            this.panel1.TabIndex = 2;
            // 
            // dashboard1
            // 
            this.dashboard1.Location = new System.Drawing.Point(0, 0);
            this.dashboard1.Name = "dashboard1";
            this.dashboard1.Size = new System.Drawing.Size(875, 705);
            this.dashboard1.TabIndex = 3;
            // 
            // addBooks1
            // 
            this.addBooks1.Location = new System.Drawing.Point(0, 0);
            this.addBooks1.Name = "addBooks1";
            this.addBooks1.Size = new System.Drawing.Size(875, 705);
            this.addBooks1.TabIndex = 2;
            // 
            // issueBooks1
            // 
            this.issueBooks1.Location = new System.Drawing.Point(0, 0);
            this.issueBooks1.Name = "issueBooks1";
            this.issueBooks1.Size = new System.Drawing.Size(875, 705);
            this.issueBooks1.TabIndex = 1;
            // 
            // returnBooks1
            // 
            this.returnBooks1.Location = new System.Drawing.Point(0, 0);
            this.returnBooks1.Name = "returnBooks1";
            this.returnBooks1.Size = new System.Drawing.Size(884, 705);
            this.returnBooks1.TabIndex = 0;
            // 
            // inquryProcess1
            // 
            this.inquryProcess1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.inquryProcess1.Location = new System.Drawing.Point(0, 0);
            this.inquryProcess1.Name = "inquryProcess1";
            this.inquryProcess1.Size = new System.Drawing.Size(875, 705);
            this.inquryProcess1.TabIndex = 3;
            // 
            // resevation1
            // 
            this.resevation1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.resevation1.Location = new System.Drawing.Point(0, 0);
            this.resevation1.Name = "resevation1";
            this.resevation1.Size = new System.Drawing.Size(875, 705);
            this.resevation1.TabIndex = 4;
            // 
            // loanProcess1
            // 
            this.loanProcess1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.loanProcess1.Location = new System.Drawing.Point(0, -2);
            this.loanProcess1.Name = "loanProcess1";
            this.loanProcess1.Size = new System.Drawing.Size(875, 707);
            this.loanProcess1.TabIndex = 5;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1109, 740);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlAdmin);
            this.Controls.Add(this.pnlLMS);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmMain";
            this.pnlLMS.ResumeLayout(false);
            this.pnlLMS.PerformLayout();
            this.pnlAdmin.ResumeLayout(false);
            this.pnlAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxAdmin)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLMS;
        private System.Windows.Forms.Label lblLMS;
        private System.Windows.Forms.Label lblExit;
        private System.Windows.Forms.Panel pnlAdmin;
        private System.Windows.Forms.PictureBox picBoxAdmin;
        private System.Windows.Forms.Label lblAdmin_Welcome;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnAdd_Books;
        private System.Windows.Forms.Button btnInqury_Process;
        private System.Windows.Forms.Button btnReturn_Process;
        private System.Windows.Forms.Button btnResevation;
        private System.Windows.Forms.Button btnLoan_Process;
        private System.Windows.Forms.Button btnIssue_Books;
        private System.Windows.Forms.Button btnLog_out;
        private System.Windows.Forms.Label lblLog_out;
        private System.Windows.Forms.Panel panel1;
        private ReturnBooks returnBooks1;
        private IssueBooks issueBooks1;
        private Dashboard dashboard1;
        private AddBooks addBooks1;
        private LoanProcess loanProcess1;
        private Resevation resevation1;
        private InquryProcess inquryProcess1;
    }
}