namespace LibraryManagementSystem
{
    partial class ReturnBooks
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMember = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblBook_issued = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.picBoxIssued = new System.Windows.Forms.PictureBox();
            this.txtBook_title = new System.Windows.Forms.TextBox();
            this.lblBook_title = new System.Windows.Forms.Label();
            this.txtIssue_email = new System.Windows.Forms.TextBox();
            this.lblIssue_contact = new System.Windows.Forms.Label();
            this.txtIssue_contact = new System.Windows.Forms.TextBox();
            this.lblIssue_email = new System.Windows.Forms.Label();
            this.txtIssue_name = new System.Windows.Forms.TextBox();
            this.lblIssue_name = new System.Windows.Forms.Label();
            this.txtIssue_id = new System.Windows.Forms.TextBox();
            this.lblIssue_id = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvReturn = new System.Windows.Forms.DataGridView();
            this.lblAll_issued_books = new System.Windows.Forms.Label();
            this.dtpIssue = new System.Windows.Forms.DateTimePicker();
            this.pnlMember.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxIssued)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturn)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMember
            // 
            this.pnlMember.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlMember.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMember.Controls.Add(this.dtpIssue);
            this.pnlMember.Controls.Add(this.btnClear);
            this.pnlMember.Controls.Add(this.btnReturn);
            this.pnlMember.Controls.Add(this.lblBook_issued);
            this.pnlMember.Controls.Add(this.txtAuthor);
            this.pnlMember.Controls.Add(this.lblAuthor);
            this.pnlMember.Controls.Add(this.picBoxIssued);
            this.pnlMember.Controls.Add(this.txtBook_title);
            this.pnlMember.Controls.Add(this.lblBook_title);
            this.pnlMember.Controls.Add(this.txtIssue_email);
            this.pnlMember.Controls.Add(this.lblIssue_contact);
            this.pnlMember.Controls.Add(this.txtIssue_contact);
            this.pnlMember.Controls.Add(this.lblIssue_email);
            this.pnlMember.Controls.Add(this.txtIssue_name);
            this.pnlMember.Controls.Add(this.lblIssue_name);
            this.pnlMember.Controls.Add(this.txtIssue_id);
            this.pnlMember.Controls.Add(this.lblIssue_id);
            this.pnlMember.Location = new System.Drawing.Point(16, 14);
            this.pnlMember.Name = "pnlMember";
            this.pnlMember.Size = new System.Drawing.Size(278, 673);
            this.pnlMember.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Maroon;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(159, 612);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(87, 43);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.Maroon;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnReturn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(24, 612);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(89, 43);
            this.btnReturn.TabIndex = 17;
            this.btnReturn.Text = "RETURN";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // lblBook_issued
            // 
            this.lblBook_issued.AutoSize = true;
            this.lblBook_issued.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblBook_issued.Location = new System.Drawing.Point(3, 519);
            this.lblBook_issued.Name = "lblBook_issued";
            this.lblBook_issued.Size = new System.Drawing.Size(96, 20);
            this.lblBook_issued.TabIndex = 15;
            this.lblBook_issued.Text = "Book Issued:";
            // 
            // txtAuthor
            // 
            this.txtAuthor.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtAuthor.Location = new System.Drawing.Point(107, 459);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(154, 27);
            this.txtAuthor.TabIndex = 14;
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblAuthor.Location = new System.Drawing.Point(29, 459);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(63, 20);
            this.lblAuthor.TabIndex = 13;
            this.lblAuthor.Text = "Author:";
            // 
            // picBoxIssued
            // 
            this.picBoxIssued.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.picBoxIssued.Location = new System.Drawing.Point(79, 14);
            this.picBoxIssued.Name = "picBoxIssued";
            this.picBoxIssued.Size = new System.Drawing.Size(123, 121);
            this.picBoxIssued.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBoxIssued.TabIndex = 12;
            this.picBoxIssued.TabStop = false;
            // 
            // txtBook_title
            // 
            this.txtBook_title.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtBook_title.Location = new System.Drawing.Point(109, 404);
            this.txtBook_title.Name = "txtBook_title";
            this.txtBook_title.Size = new System.Drawing.Size(154, 27);
            this.txtBook_title.TabIndex = 11;
            // 
            // lblBook_title
            // 
            this.lblBook_title.AutoSize = true;
            this.lblBook_title.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblBook_title.Location = new System.Drawing.Point(16, 404);
            this.lblBook_title.Name = "lblBook_title";
            this.lblBook_title.Size = new System.Drawing.Size(83, 20);
            this.lblBook_title.TabIndex = 10;
            this.lblBook_title.Text = "Book Title:";
            // 
            // txtIssue_email
            // 
            this.txtIssue_email.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtIssue_email.Location = new System.Drawing.Point(109, 344);
            this.txtIssue_email.Name = "txtIssue_email";
            this.txtIssue_email.Size = new System.Drawing.Size(154, 27);
            this.txtIssue_email.TabIndex = 9;
            // 
            // lblIssue_contact
            // 
            this.lblIssue_contact.AutoSize = true;
            this.lblIssue_contact.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblIssue_contact.Location = new System.Drawing.Point(11, 289);
            this.lblIssue_contact.Name = "lblIssue_contact";
            this.lblIssue_contact.Size = new System.Drawing.Size(90, 20);
            this.lblIssue_contact.TabIndex = 8;
            this.lblIssue_contact.Text = "Contact No:";
            // 
            // txtIssue_contact
            // 
            this.txtIssue_contact.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtIssue_contact.Location = new System.Drawing.Point(107, 289);
            this.txtIssue_contact.Name = "txtIssue_contact";
            this.txtIssue_contact.Size = new System.Drawing.Size(156, 27);
            this.txtIssue_contact.TabIndex = 7;
            // 
            // lblIssue_email
            // 
            this.lblIssue_email.AutoSize = true;
            this.lblIssue_email.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblIssue_email.Location = new System.Drawing.Point(27, 351);
            this.lblIssue_email.Name = "lblIssue_email";
            this.lblIssue_email.Size = new System.Drawing.Size(54, 20);
            this.lblIssue_email.TabIndex = 6;
            this.lblIssue_email.Text = "Email:";
            this.lblIssue_email.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtIssue_name
            // 
            this.txtIssue_name.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtIssue_name.Location = new System.Drawing.Point(107, 231);
            this.txtIssue_name.Name = "txtIssue_name";
            this.txtIssue_name.Size = new System.Drawing.Size(156, 27);
            this.txtIssue_name.TabIndex = 5;
            // 
            // lblIssue_name
            // 
            this.lblIssue_name.AutoSize = true;
            this.lblIssue_name.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblIssue_name.Location = new System.Drawing.Point(29, 231);
            this.lblIssue_name.Name = "lblIssue_name";
            this.lblIssue_name.Size = new System.Drawing.Size(53, 20);
            this.lblIssue_name.TabIndex = 4;
            this.lblIssue_name.Text = "Name:";
            // 
            // txtIssue_id
            // 
            this.txtIssue_id.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtIssue_id.Location = new System.Drawing.Point(107, 170);
            this.txtIssue_id.Name = "txtIssue_id";
            this.txtIssue_id.Size = new System.Drawing.Size(156, 27);
            this.txtIssue_id.TabIndex = 3;
            // 
            // lblIssue_id
            // 
            this.lblIssue_id.AutoSize = true;
            this.lblIssue_id.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblIssue_id.Location = new System.Drawing.Point(10, 170);
            this.lblIssue_id.Name = "lblIssue_id";
            this.lblIssue_id.Size = new System.Drawing.Size(71, 20);
            this.lblIssue_id.TabIndex = 2;
            this.lblIssue_id.Text = "Issue ID:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dgvReturn);
            this.panel2.Controls.Add(this.lblAll_issued_books);
            this.panel2.Location = new System.Drawing.Point(311, 14);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(549, 673);
            this.panel2.TabIndex = 1;
            // 
            // dgvReturn
            // 
            this.dgvReturn.AllowUserToAddRows = false;
            this.dgvReturn.AllowUserToDeleteRows = false;
            this.dgvReturn.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvReturn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReturn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvReturn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReturn.EnableHeadersVisualStyles = false;
            this.dgvReturn.Location = new System.Drawing.Point(17, 45);
            this.dgvReturn.Name = "dgvReturn";
            this.dgvReturn.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReturn.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvReturn.RowHeadersVisible = false;
            this.dgvReturn.Size = new System.Drawing.Size(515, 610);
            this.dgvReturn.TabIndex = 1;
            this.dgvReturn.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReturn_CellClick);
            // 
            // lblAll_issued_books
            // 
            this.lblAll_issued_books.AutoSize = true;
            this.lblAll_issued_books.Font = new System.Drawing.Font("Sitka Small", 14F, System.Drawing.FontStyle.Italic);
            this.lblAll_issued_books.Location = new System.Drawing.Point(20, 14);
            this.lblAll_issued_books.Name = "lblAll_issued_books";
            this.lblAll_issued_books.Size = new System.Drawing.Size(167, 28);
            this.lblAll_issued_books.TabIndex = 0;
            this.lblAll_issued_books.Text = "All Issued Books";
            this.lblAll_issued_books.Click += new System.EventHandler(this.label1_Click);
            // 
            // dtpIssue
            // 
            this.dtpIssue.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.dtpIssue.Location = new System.Drawing.Point(105, 519);
            this.dtpIssue.Name = "dtpIssue";
            this.dtpIssue.Size = new System.Drawing.Size(153, 24);
            this.dtpIssue.TabIndex = 45;
            // 
            // ReturnBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlMember);
            this.Name = "ReturnBooks";
            this.Size = new System.Drawing.Size(875, 700);
            this.pnlMember.ResumeLayout(false);
            this.pnlMember.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxIssued)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMember;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblAll_issued_books;
        private System.Windows.Forms.TextBox txtIssue_id;
        private System.Windows.Forms.Label lblIssue_id;
        private System.Windows.Forms.DataGridView dgvReturn;
        private System.Windows.Forms.TextBox txtBook_title;
        private System.Windows.Forms.Label lblBook_title;
        private System.Windows.Forms.TextBox txtIssue_email;
        private System.Windows.Forms.Label lblIssue_contact;
        private System.Windows.Forms.TextBox txtIssue_contact;
        private System.Windows.Forms.Label lblIssue_email;
        private System.Windows.Forms.TextBox txtIssue_name;
        private System.Windows.Forms.Label lblIssue_name;
        private System.Windows.Forms.PictureBox picBoxIssued;
        private System.Windows.Forms.Label lblBook_issued;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.DateTimePicker dtpIssue;
    }
}
