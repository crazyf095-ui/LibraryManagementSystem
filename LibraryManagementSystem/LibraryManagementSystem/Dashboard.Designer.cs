namespace LibraryManagementSystem
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.pnlDashbord = new System.Windows.Forms.Panel();
            this.pnlReturned_book = new System.Windows.Forms.Panel();
            this.dashboard_RB = new System.Windows.Forms.Label();
            this.picBoxReturned_books = new System.Windows.Forms.PictureBox();
            this.lblReturned_books = new System.Windows.Forms.Label();
            this.pnlIssued_books = new System.Windows.Forms.Panel();
            this.dashboard_IB = new System.Windows.Forms.Label();
            this.picBoxIssued_books = new System.Windows.Forms.PictureBox();
            this.lblIssued_books = new System.Windows.Forms.Label();
            this.pnlAvailable_books = new System.Windows.Forms.Panel();
            this.dashboard_AB = new System.Windows.Forms.Label();
            this.picBoxAvailable_books = new System.Windows.Forms.PictureBox();
            this.lblAvailable_books = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlDashbord.SuspendLayout();
            this.pnlReturned_book.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxReturned_books)).BeginInit();
            this.pnlIssued_books.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxIssued_books)).BeginInit();
            this.pnlAvailable_books.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxAvailable_books)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlDashbord
            // 
            this.pnlDashbord.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlDashbord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDashbord.Controls.Add(this.pnlReturned_book);
            this.pnlDashbord.Controls.Add(this.pnlIssued_books);
            this.pnlDashbord.Controls.Add(this.pnlAvailable_books);
            this.pnlDashbord.Location = new System.Drawing.Point(13, 17);
            this.pnlDashbord.Name = "pnlDashbord";
            this.pnlDashbord.Size = new System.Drawing.Size(848, 199);
            this.pnlDashbord.TabIndex = 0;
            // 
            // pnlReturned_book
            // 
            this.pnlReturned_book.BackColor = System.Drawing.Color.CornflowerBlue;
            this.pnlReturned_book.Controls.Add(this.dashboard_RB);
            this.pnlReturned_book.Controls.Add(this.picBoxReturned_books);
            this.pnlReturned_book.Controls.Add(this.lblReturned_books);
            this.pnlReturned_book.Location = new System.Drawing.Point(577, 14);
            this.pnlReturned_book.Name = "pnlReturned_book";
            this.pnlReturned_book.Size = new System.Drawing.Size(225, 170);
            this.pnlReturned_book.TabIndex = 2;
            // 
            // dashboard_RB
            // 
            this.dashboard_RB.AutoSize = true;
            this.dashboard_RB.Font = new System.Drawing.Font("Sitka Small", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboard_RB.ForeColor = System.Drawing.Color.White;
            this.dashboard_RB.Location = new System.Drawing.Point(175, 114);
            this.dashboard_RB.Name = "dashboard_RB";
            this.dashboard_RB.Size = new System.Drawing.Size(35, 40);
            this.dashboard_RB.TabIndex = 2;
            this.dashboard_RB.Text = "0";
            // 
            // picBoxReturned_books
            // 
            this.picBoxReturned_books.Image = ((System.Drawing.Image)(resources.GetObject("picBoxReturned_books.Image")));
            this.picBoxReturned_books.Location = new System.Drawing.Point(13, 54);
            this.picBoxReturned_books.Name = "picBoxReturned_books";
            this.picBoxReturned_books.Size = new System.Drawing.Size(100, 100);
            this.picBoxReturned_books.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxReturned_books.TabIndex = 1;
            this.picBoxReturned_books.TabStop = false;
            // 
            // lblReturned_books
            // 
            this.lblReturned_books.AutoSize = true;
            this.lblReturned_books.Font = new System.Drawing.Font("Sitka Small", 14F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturned_books.ForeColor = System.Drawing.Color.White;
            this.lblReturned_books.Location = new System.Drawing.Point(59, 16);
            this.lblReturned_books.Name = "lblReturned_books";
            this.lblReturned_books.Size = new System.Drawing.Size(160, 28);
            this.lblReturned_books.TabIndex = 0;
            this.lblReturned_books.Text = "Returned Books";
            // 
            // pnlIssued_books
            // 
            this.pnlIssued_books.BackColor = System.Drawing.Color.LightCoral;
            this.pnlIssued_books.Controls.Add(this.dashboard_IB);
            this.pnlIssued_books.Controls.Add(this.picBoxIssued_books);
            this.pnlIssued_books.Controls.Add(this.lblIssued_books);
            this.pnlIssued_books.Location = new System.Drawing.Point(311, 14);
            this.pnlIssued_books.Name = "pnlIssued_books";
            this.pnlIssued_books.Size = new System.Drawing.Size(225, 170);
            this.pnlIssued_books.TabIndex = 1;
            // 
            // dashboard_IB
            // 
            this.dashboard_IB.AutoSize = true;
            this.dashboard_IB.Font = new System.Drawing.Font("Sitka Small", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboard_IB.ForeColor = System.Drawing.Color.White;
            this.dashboard_IB.Location = new System.Drawing.Point(175, 114);
            this.dashboard_IB.Name = "dashboard_IB";
            this.dashboard_IB.Size = new System.Drawing.Size(35, 40);
            this.dashboard_IB.TabIndex = 2;
            this.dashboard_IB.Text = "0";
            // 
            // picBoxIssued_books
            // 
            this.picBoxIssued_books.Image = ((System.Drawing.Image)(resources.GetObject("picBoxIssued_books.Image")));
            this.picBoxIssued_books.Location = new System.Drawing.Point(13, 54);
            this.picBoxIssued_books.Name = "picBoxIssued_books";
            this.picBoxIssued_books.Size = new System.Drawing.Size(100, 100);
            this.picBoxIssued_books.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxIssued_books.TabIndex = 1;
            this.picBoxIssued_books.TabStop = false;
            // 
            // lblIssued_books
            // 
            this.lblIssued_books.AutoSize = true;
            this.lblIssued_books.Font = new System.Drawing.Font("Sitka Small", 14F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIssued_books.ForeColor = System.Drawing.Color.White;
            this.lblIssued_books.Location = new System.Drawing.Point(86, 16);
            this.lblIssued_books.Name = "lblIssued_books";
            this.lblIssued_books.Size = new System.Drawing.Size(136, 28);
            this.lblIssued_books.TabIndex = 0;
            this.lblIssued_books.Text = "Issued Books";
            // 
            // pnlAvailable_books
            // 
            this.pnlAvailable_books.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.pnlAvailable_books.Controls.Add(this.dashboard_AB);
            this.pnlAvailable_books.Controls.Add(this.picBoxAvailable_books);
            this.pnlAvailable_books.Controls.Add(this.lblAvailable_books);
            this.pnlAvailable_books.Location = new System.Drawing.Point(42, 14);
            this.pnlAvailable_books.Name = "pnlAvailable_books";
            this.pnlAvailable_books.Size = new System.Drawing.Size(225, 170);
            this.pnlAvailable_books.TabIndex = 0;
            // 
            // dashboard_AB
            // 
            this.dashboard_AB.AutoSize = true;
            this.dashboard_AB.Font = new System.Drawing.Font("Sitka Small", 20F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboard_AB.ForeColor = System.Drawing.Color.White;
            this.dashboard_AB.Location = new System.Drawing.Point(175, 114);
            this.dashboard_AB.Name = "dashboard_AB";
            this.dashboard_AB.Size = new System.Drawing.Size(35, 40);
            this.dashboard_AB.TabIndex = 2;
            this.dashboard_AB.Text = "0";
            // 
            // picBoxAvailable_books
            // 
            this.picBoxAvailable_books.Image = ((System.Drawing.Image)(resources.GetObject("picBoxAvailable_books.Image")));
            this.picBoxAvailable_books.Location = new System.Drawing.Point(13, 54);
            this.picBoxAvailable_books.Name = "picBoxAvailable_books";
            this.picBoxAvailable_books.Size = new System.Drawing.Size(100, 100);
            this.picBoxAvailable_books.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxAvailable_books.TabIndex = 1;
            this.picBoxAvailable_books.TabStop = false;
            // 
            // lblAvailable_books
            // 
            this.lblAvailable_books.AutoSize = true;
            this.lblAvailable_books.Font = new System.Drawing.Font("Sitka Small", 14F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailable_books.ForeColor = System.Drawing.Color.White;
            this.lblAvailable_books.Location = new System.Drawing.Point(59, 16);
            this.lblAvailable_books.Name = "lblAvailable_books";
            this.lblAvailable_books.Size = new System.Drawing.Size(160, 28);
            this.lblAvailable_books.TabIndex = 0;
            this.lblAvailable_books.Text = "Available Books";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(13, 239);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(848, 359);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pnlDashbord);
            this.Name = "Dashboard";
            this.Size = new System.Drawing.Size(875, 623);
            this.pnlDashbord.ResumeLayout(false);
            this.pnlReturned_book.ResumeLayout(false);
            this.pnlReturned_book.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxReturned_books)).EndInit();
            this.pnlIssued_books.ResumeLayout(false);
            this.pnlIssued_books.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxIssued_books)).EndInit();
            this.pnlAvailable_books.ResumeLayout(false);
            this.pnlAvailable_books.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxAvailable_books)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDashbord;
        private System.Windows.Forms.Panel pnlAvailable_books;
        private System.Windows.Forms.Label lblAvailable_books;
        private System.Windows.Forms.Label dashboard_AB;
        private System.Windows.Forms.PictureBox picBoxAvailable_books;
        private System.Windows.Forms.Panel pnlIssued_books;
        private System.Windows.Forms.Label dashboard_IB;
        private System.Windows.Forms.PictureBox picBoxIssued_books;
        private System.Windows.Forms.Label lblIssued_books;
        private System.Windows.Forms.Panel pnlReturned_book;
        private System.Windows.Forms.Label dashboard_RB;
        private System.Windows.Forms.PictureBox picBoxReturned_books;
        private System.Windows.Forms.Label lblReturned_books;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
