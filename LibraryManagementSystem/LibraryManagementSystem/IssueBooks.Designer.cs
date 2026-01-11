namespace LibraryManagementSystem
{
    partial class IssueBooks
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dtpReturn = new System.Windows.Forms.DateTimePicker();
            this.lblReturn = new System.Windows.Forms.Label();
            this.dtpIssue = new System.Windows.Forms.DateTimePicker();
            this.cmbAuthor = new System.Windows.Forms.ComboBox();
            this.cmbBook_title = new System.Windows.Forms.ComboBox();
            this.picBoxIssued = new System.Windows.Forms.PictureBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblContact_no = new System.Windows.Forms.Label();
            this.txtContact_no = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtIssue_id = new System.Windows.Forms.TextBox();
            this.lblIssue_id = new System.Windows.Forms.Label();
            this.lblIssued = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblBook_title = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxIssued)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(12, 15);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(849, 375);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Sitka Small", 14F, System.Drawing.FontStyle.Italic);
            this.label1.Location = new System.Drawing.Point(51, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "All Issued Books";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(15, 65);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(817, 290);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.cmbStatus);
            this.panel2.Controls.Add(this.lblStatus);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnUpdate);
            this.panel2.Controls.Add(this.btnAdd);
            this.panel2.Controls.Add(this.dtpReturn);
            this.panel2.Controls.Add(this.lblReturn);
            this.panel2.Controls.Add(this.dtpIssue);
            this.panel2.Controls.Add(this.cmbAuthor);
            this.panel2.Controls.Add(this.cmbBook_title);
            this.panel2.Controls.Add(this.picBoxIssued);
            this.panel2.Controls.Add(this.txtEmail);
            this.panel2.Controls.Add(this.lblContact_no);
            this.panel2.Controls.Add(this.txtContact_no);
            this.panel2.Controls.Add(this.lblEmail);
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.lblName);
            this.panel2.Controls.Add(this.txtIssue_id);
            this.panel2.Controls.Add(this.lblIssue_id);
            this.panel2.Controls.Add(this.lblIssued);
            this.panel2.Controls.Add(this.lblAuthor);
            this.panel2.Controls.Add(this.lblBook_title);
            this.panel2.Location = new System.Drawing.Point(12, 407);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(849, 271);
            this.panel2.TabIndex = 1;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Return",
            "Not Return"});
            this.cmbStatus.Location = new System.Drawing.Point(671, 24);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(161, 27);
            this.cmbStatus.TabIndex = 42;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblStatus.Location = new System.Drawing.Point(607, 29);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(58, 20);
            this.lblStatus.TabIndex = 41;
            this.lblStatus.Text = "Status:";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Navy;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumBlue;
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumBlue;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(493, 210);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(82, 41);
            this.btnClear.TabIndex = 40;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Navy;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumBlue;
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumBlue;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(376, 210);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(79, 41);
            this.btnDelete.TabIndex = 39;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Navy;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumBlue;
            this.btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumBlue;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(251, 210);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(82, 41);
            this.btnUpdate.TabIndex = 38;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Navy;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumBlue;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumBlue;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(133, 210);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(79, 41);
            this.btnAdd.TabIndex = 37;
            this.btnAdd.Text = "ADD";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dtpReturn
            // 
            this.dtpReturn.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.dtpReturn.Location = new System.Drawing.Point(397, 159);
            this.dtpReturn.Name = "dtpReturn";
            this.dtpReturn.Size = new System.Drawing.Size(236, 24);
            this.dtpReturn.TabIndex = 36;
            // 
            // lblReturn
            // 
            this.lblReturn.AutoSize = true;
            this.lblReturn.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblReturn.Location = new System.Drawing.Point(325, 159);
            this.lblReturn.Name = "lblReturn";
            this.lblReturn.Size = new System.Drawing.Size(62, 20);
            this.lblReturn.TabIndex = 35;
            this.lblReturn.Text = "Return:";
            // 
            // dtpIssue
            // 
            this.dtpIssue.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.dtpIssue.Location = new System.Drawing.Point(397, 115);
            this.dtpIssue.Name = "dtpIssue";
            this.dtpIssue.Size = new System.Drawing.Size(236, 24);
            this.dtpIssue.TabIndex = 34;
            // 
            // cmbAuthor
            // 
            this.cmbAuthor.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.cmbAuthor.FormattingEnabled = true;
            this.cmbAuthor.Location = new System.Drawing.Point(397, 68);
            this.cmbAuthor.Name = "cmbAuthor";
            this.cmbAuthor.Size = new System.Drawing.Size(161, 27);
            this.cmbAuthor.TabIndex = 33;
            // 
            // cmbBook_title
            // 
            this.cmbBook_title.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.cmbBook_title.FormattingEnabled = true;
            this.cmbBook_title.Location = new System.Drawing.Point(397, 22);
            this.cmbBook_title.Name = "cmbBook_title";
            this.cmbBook_title.Size = new System.Drawing.Size(161, 27);
            this.cmbBook_title.TabIndex = 32;
            this.cmbBook_title.SelectedIndexChanged += new System.EventHandler(this.cmbBook_title_SelectedIndexChanged);
            // 
            // picBoxIssued
            // 
            this.picBoxIssued.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.picBoxIssued.Location = new System.Drawing.Point(671, 96);
            this.picBoxIssued.Name = "picBoxIssued";
            this.picBoxIssued.Size = new System.Drawing.Size(138, 140);
            this.picBoxIssued.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBoxIssued.TabIndex = 31;
            this.picBoxIssued.TabStop = false;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtEmail.Location = new System.Drawing.Point(112, 153);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(170, 24);
            this.txtEmail.TabIndex = 30;
            // 
            // lblContact_no
            // 
            this.lblContact_no.AutoSize = true;
            this.lblContact_no.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblContact_no.Location = new System.Drawing.Point(3, 112);
            this.lblContact_no.Name = "lblContact_no";
            this.lblContact_no.Size = new System.Drawing.Size(90, 20);
            this.lblContact_no.TabIndex = 29;
            this.lblContact_no.Text = "Contact No:";
            // 
            // txtContact_no
            // 
            this.txtContact_no.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtContact_no.Location = new System.Drawing.Point(112, 110);
            this.txtContact_no.Name = "txtContact_no";
            this.txtContact_no.Size = new System.Drawing.Size(170, 24);
            this.txtContact_no.TabIndex = 28;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblEmail.Location = new System.Drawing.Point(35, 159);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(54, 20);
            this.lblEmail.TabIndex = 27;
            this.lblEmail.Text = "Email:";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtName.Location = new System.Drawing.Point(112, 68);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(170, 24);
            this.txtName.TabIndex = 26;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblName.Location = new System.Drawing.Point(37, 68);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(53, 20);
            this.lblName.TabIndex = 25;
            this.lblName.Text = "Name:";
            // 
            // txtIssue_id
            // 
            this.txtIssue_id.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtIssue_id.Location = new System.Drawing.Point(112, 24);
            this.txtIssue_id.Name = "txtIssue_id";
            this.txtIssue_id.Size = new System.Drawing.Size(170, 24);
            this.txtIssue_id.TabIndex = 24;
            // 
            // lblIssue_id
            // 
            this.lblIssue_id.AutoSize = true;
            this.lblIssue_id.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblIssue_id.Location = new System.Drawing.Point(18, 24);
            this.lblIssue_id.Name = "lblIssue_id";
            this.lblIssue_id.Size = new System.Drawing.Size(71, 20);
            this.lblIssue_id.TabIndex = 23;
            this.lblIssue_id.Text = "Issue ID:";
            // 
            // lblIssued
            // 
            this.lblIssued.AutoSize = true;
            this.lblIssued.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblIssued.Location = new System.Drawing.Point(335, 112);
            this.lblIssued.Name = "lblIssued";
            this.lblIssued.Size = new System.Drawing.Size(50, 20);
            this.lblIssued.TabIndex = 21;
            this.lblIssued.Text = "Issue:";
            this.lblIssued.Click += new System.EventHandler(this.lblBook_issued_Click);
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblAuthor.Location = new System.Drawing.Point(322, 68);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(63, 20);
            this.lblAuthor.TabIndex = 19;
            this.lblAuthor.Text = "Author:";
            // 
            // lblBook_title
            // 
            this.lblBook_title.AutoSize = true;
            this.lblBook_title.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblBook_title.Location = new System.Drawing.Point(303, 18);
            this.lblBook_title.Name = "lblBook_title";
            this.lblBook_title.Size = new System.Drawing.Size(83, 20);
            this.lblBook_title.TabIndex = 17;
            this.lblBook_title.Text = "Book Title:";
            // 
            // IssueBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "IssueBooks";
            this.Size = new System.Drawing.Size(875, 700);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxIssued)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblIssued;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblBook_title;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblContact_no;
        private System.Windows.Forms.TextBox txtContact_no;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtIssue_id;
        private System.Windows.Forms.Label lblIssue_id;
        private System.Windows.Forms.PictureBox picBoxIssued;
        private System.Windows.Forms.ComboBox cmbAuthor;
        private System.Windows.Forms.ComboBox cmbBook_title;
        private System.Windows.Forms.DateTimePicker dtpReturn;
        private System.Windows.Forms.Label lblReturn;
        private System.Windows.Forms.DateTimePicker dtpIssue;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
    }
}
