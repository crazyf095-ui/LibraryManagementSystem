namespace LibraryManagementSystem
{
    partial class AddBooks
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvAddBook = new System.Windows.Forms.DataGridView();
            this.lblAll_issued_books = new System.Windows.Forms.Label();
            this.pnlMember = new System.Windows.Forms.Panel();
            this.btnAddBook__Import = new System.Windows.Forms.Button();
            this.btnAddBook_Book_clear = new System.Windows.Forms.Button();
            this.btnAddBook_Book_delete = new System.Windows.Forms.Button();
            this.cbAddBook_Status = new System.Windows.Forms.ComboBox();
            this.lblAddBook_Status = new System.Windows.Forms.Label();
            this.DTPAddBook_Publisher = new System.Windows.Forms.DateTimePicker();
            this.btnAddBook_Book_update = new System.Windows.Forms.Button();
            this.btnAddBook_Book_add = new System.Windows.Forms.Button();
            this.lblAddBook__issued = new System.Windows.Forms.Label();
            this.txtAddBook_Author = new System.Windows.Forms.TextBox();
            this.lblAddBook_Author = new System.Windows.Forms.Label();
            this.picAddBook = new System.Windows.Forms.PictureBox();
            this.txtAddBook_title = new System.Windows.Forms.TextBox();
            this.lblAddBook__title = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddBook)).BeginInit();
            this.pnlMember.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAddBook)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dgvAddBook);
            this.panel2.Controls.Add(this.lblAll_issued_books);
            this.panel2.Location = new System.Drawing.Point(310, 14);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(549, 673);
            this.panel2.TabIndex = 3;
            // 
            // dgvAddBook
            // 
            this.dgvAddBook.AllowUserToAddRows = false;
            this.dgvAddBook.AllowUserToDeleteRows = false;
            this.dgvAddBook.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvAddBook.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAddBook.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAddBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAddBook.EnableHeadersVisualStyles = false;
            this.dgvAddBook.Location = new System.Drawing.Point(17, 45);
            this.dgvAddBook.Name = "dgvAddBook";
            this.dgvAddBook.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAddBook.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAddBook.RowHeadersVisible = false;
            this.dgvAddBook.Size = new System.Drawing.Size(515, 610);
            this.dgvAddBook.TabIndex = 1;
            this.dgvAddBook.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAddBook_CellClick);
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
            // 
            // pnlMember
            // 
            this.pnlMember.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlMember.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMember.Controls.Add(this.btnAddBook__Import);
            this.pnlMember.Controls.Add(this.btnAddBook_Book_clear);
            this.pnlMember.Controls.Add(this.btnAddBook_Book_delete);
            this.pnlMember.Controls.Add(this.cbAddBook_Status);
            this.pnlMember.Controls.Add(this.lblAddBook_Status);
            this.pnlMember.Controls.Add(this.DTPAddBook_Publisher);
            this.pnlMember.Controls.Add(this.btnAddBook_Book_update);
            this.pnlMember.Controls.Add(this.btnAddBook_Book_add);
            this.pnlMember.Controls.Add(this.lblAddBook__issued);
            this.pnlMember.Controls.Add(this.txtAddBook_Author);
            this.pnlMember.Controls.Add(this.lblAddBook_Author);
            this.pnlMember.Controls.Add(this.picAddBook);
            this.pnlMember.Controls.Add(this.txtAddBook_title);
            this.pnlMember.Controls.Add(this.lblAddBook__title);
            this.pnlMember.Location = new System.Drawing.Point(15, 14);
            this.pnlMember.Name = "pnlMember";
            this.pnlMember.Size = new System.Drawing.Size(278, 673);
            this.pnlMember.TabIndex = 2;
            // 
            // btnAddBook__Import
            // 
            this.btnAddBook__Import.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.btnAddBook__Import.FlatAppearance.BorderSize = 0;
            this.btnAddBook__Import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook__Import.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAddBook__Import.Location = new System.Drawing.Point(91, 111);
            this.btnAddBook__Import.Name = "btnAddBook__Import";
            this.btnAddBook__Import.Size = new System.Drawing.Size(100, 27);
            this.btnAddBook__Import.TabIndex = 37;
            this.btnAddBook__Import.Text = "Import";
            this.btnAddBook__Import.UseVisualStyleBackColor = false;
            this.btnAddBook__Import.Click += new System.EventHandler(this.btnAddBook__Import_Click);
            // 
            // btnAddBook_Book_clear
            // 
            this.btnAddBook_Book_clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.btnAddBook_Book_clear.FlatAppearance.BorderSize = 0;
            this.btnAddBook_Book_clear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_clear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook_Book_clear.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook_Book_clear.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAddBook_Book_clear.Location = new System.Drawing.Point(152, 534);
            this.btnAddBook_Book_clear.Name = "btnAddBook_Book_clear";
            this.btnAddBook_Book_clear.Size = new System.Drawing.Size(96, 43);
            this.btnAddBook_Book_clear.TabIndex = 36;
            this.btnAddBook_Book_clear.Text = "CLEAR";
            this.btnAddBook_Book_clear.UseVisualStyleBackColor = false;
            this.btnAddBook_Book_clear.Click += new System.EventHandler(this.btnAddBook_Book_clear_Click);
            // 
            // btnAddBook_Book_delete
            // 
            this.btnAddBook_Book_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.btnAddBook_Book_delete.FlatAppearance.BorderSize = 0;
            this.btnAddBook_Book_delete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_delete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook_Book_delete.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook_Book_delete.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAddBook_Book_delete.Location = new System.Drawing.Point(26, 534);
            this.btnAddBook_Book_delete.Name = "btnAddBook_Book_delete";
            this.btnAddBook_Book_delete.Size = new System.Drawing.Size(89, 43);
            this.btnAddBook_Book_delete.TabIndex = 35;
            this.btnAddBook_Book_delete.Text = "DELETE";
            this.btnAddBook_Book_delete.UseVisualStyleBackColor = false;
            this.btnAddBook_Book_delete.Click += new System.EventHandler(this.btnAddBook_Book_delete_Click);
            // 
            // cbAddBook_Status
            // 
            this.cbAddBook_Status.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.cbAddBook_Status.FormattingEnabled = true;
            this.cbAddBook_Status.Items.AddRange(new object[] {
            "Available",
            "Not available"});
            this.cbAddBook_Status.Location = new System.Drawing.Point(143, 324);
            this.cbAddBook_Status.Name = "cbAddBook_Status";
            this.cbAddBook_Status.Size = new System.Drawing.Size(117, 27);
            this.cbAddBook_Status.TabIndex = 34;
            // 
            // lblAddBook_Status
            // 
            this.lblAddBook_Status.AutoSize = true;
            this.lblAddBook_Status.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblAddBook_Status.Location = new System.Drawing.Point(11, 324);
            this.lblAddBook_Status.Name = "lblAddBook_Status";
            this.lblAddBook_Status.Size = new System.Drawing.Size(126, 20);
            this.lblAddBook_Status.TabIndex = 33;
            this.lblAddBook_Status.Text = "Available Status:";
            // 
            // DTPAddBook_Publisher
            // 
            this.DTPAddBook_Publisher.Font = new System.Drawing.Font("Sitka Small", 9F, System.Drawing.FontStyle.Italic);
            this.DTPAddBook_Publisher.Location = new System.Drawing.Point(93, 279);
            this.DTPAddBook_Publisher.Name = "DTPAddBook_Publisher";
            this.DTPAddBook_Publisher.Size = new System.Drawing.Size(165, 22);
            this.DTPAddBook_Publisher.TabIndex = 19;
            // 
            // btnAddBook_Book_update
            // 
            this.btnAddBook_Book_update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.btnAddBook_Book_update.FlatAppearance.BorderSize = 0;
            this.btnAddBook_Book_update.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_update.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook_Book_update.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook_Book_update.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAddBook_Book_update.Location = new System.Drawing.Point(152, 437);
            this.btnAddBook_Book_update.Name = "btnAddBook_Book_update";
            this.btnAddBook_Book_update.Size = new System.Drawing.Size(96, 43);
            this.btnAddBook_Book_update.TabIndex = 18;
            this.btnAddBook_Book_update.Text = "UPDATE";
            this.btnAddBook_Book_update.UseVisualStyleBackColor = false;
            this.btnAddBook_Book_update.Click += new System.EventHandler(this.btnAddBook_Book_update_Click);
            // 
            // btnAddBook_Book_add
            // 
            this.btnAddBook_Book_add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.btnAddBook_Book_add.FlatAppearance.BorderSize = 0;
            this.btnAddBook_Book_add.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_add.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaGreen;
            this.btnAddBook_Book_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook_Book_add.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook_Book_add.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAddBook_Book_add.Location = new System.Drawing.Point(26, 437);
            this.btnAddBook_Book_add.Name = "btnAddBook_Book_add";
            this.btnAddBook_Book_add.Size = new System.Drawing.Size(89, 43);
            this.btnAddBook_Book_add.TabIndex = 17;
            this.btnAddBook_Book_add.Text = "ADD";
            this.btnAddBook_Book_add.UseVisualStyleBackColor = false;
            this.btnAddBook_Book_add.Click += new System.EventHandler(this.btnAddBook_Book_add_Click);
            // 
            // lblAddBook__issued
            // 
            this.lblAddBook__issued.AutoSize = true;
            this.lblAddBook__issued.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblAddBook__issued.Location = new System.Drawing.Point(11, 278);
            this.lblAddBook__issued.Name = "lblAddBook__issued";
            this.lblAddBook__issued.Size = new System.Drawing.Size(82, 20);
            this.lblAddBook__issued.TabIndex = 15;
            this.lblAddBook__issued.Text = "Bublished:";
            // 
            // txtAddBook_Author
            // 
            this.txtAddBook_Author.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtAddBook_Author.Location = new System.Drawing.Point(91, 218);
            this.txtAddBook_Author.Name = "txtAddBook_Author";
            this.txtAddBook_Author.Size = new System.Drawing.Size(168, 27);
            this.txtAddBook_Author.TabIndex = 14;
            // 
            // lblAddBook_Author
            // 
            this.lblAddBook_Author.AutoSize = true;
            this.lblAddBook_Author.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblAddBook_Author.Location = new System.Drawing.Point(27, 218);
            this.lblAddBook_Author.Name = "lblAddBook_Author";
            this.lblAddBook_Author.Size = new System.Drawing.Size(63, 20);
            this.lblAddBook_Author.TabIndex = 13;
            this.lblAddBook_Author.Text = "Author:";
            // 
            // picAddBook
            // 
            this.picAddBook.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.picAddBook.Location = new System.Drawing.Point(91, 14);
            this.picAddBook.Name = "picAddBook";
            this.picAddBook.Size = new System.Drawing.Size(100, 100);
            this.picAddBook.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAddBook.TabIndex = 12;
            this.picAddBook.TabStop = false;
            // 
            // txtAddBook_title
            // 
            this.txtAddBook_title.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Italic);
            this.txtAddBook_title.Location = new System.Drawing.Point(93, 163);
            this.txtAddBook_title.Name = "txtAddBook_title";
            this.txtAddBook_title.Size = new System.Drawing.Size(168, 27);
            this.txtAddBook_title.TabIndex = 11;
            // 
            // lblAddBook__title
            // 
            this.lblAddBook__title.AutoSize = true;
            this.lblAddBook__title.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblAddBook__title.Location = new System.Drawing.Point(7, 163);
            this.lblAddBook__title.Name = "lblAddBook__title";
            this.lblAddBook__title.Size = new System.Drawing.Size(83, 20);
            this.lblAddBook__title.TabIndex = 10;
            this.lblAddBook__title.Text = "Book Title:";
            // 
            // AddBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlMember);
            this.Name = "AddBooks";
            this.Size = new System.Drawing.Size(875, 700);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddBook)).EndInit();
            this.pnlMember.ResumeLayout(false);
            this.pnlMember.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAddBook)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvAddBook;
        private System.Windows.Forms.Label lblAll_issued_books;
        private System.Windows.Forms.Panel pnlMember;
        private System.Windows.Forms.DateTimePicker DTPAddBook_Publisher;
        private System.Windows.Forms.Label lblAddBook__issued;
        private System.Windows.Forms.TextBox txtAddBook_Author;
        private System.Windows.Forms.Label lblAddBook_Author;
        private System.Windows.Forms.PictureBox picAddBook;
        private System.Windows.Forms.TextBox txtAddBook_title;
        private System.Windows.Forms.Label lblAddBook__title;
        private System.Windows.Forms.ComboBox cbAddBook_Status;
        private System.Windows.Forms.Label lblAddBook_Status;
        private System.Windows.Forms.Button btnAddBook_Book_update;
        private System.Windows.Forms.Button btnAddBook_Book_add;
        private System.Windows.Forms.Button btnAddBook_Book_clear;
        private System.Windows.Forms.Button btnAddBook_Book_delete;
        private System.Windows.Forms.Button btnAddBook__Import;
    }
}
