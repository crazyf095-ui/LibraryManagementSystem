namespace LibraryManagementSystem
{
    partial class frmRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegister));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblExit = new System.Windows.Forms.Label();
            this.checkReg_Password = new System.Windows.Forms.CheckBox();
            this.btnSignin = new System.Windows.Forms.Button();
            this.lblRegister = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtReg_Password = new System.Windows.Forms.TextBox();
            this.lblReg_Password = new System.Windows.Forms.Label();
            this.txtReg_Username = new System.Windows.Forms.TextBox();
            this.lblReg_Username = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtReg_Email = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Firebrick;
            this.panel1.Controls.Add(this.lblExit);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(320, 42);
            this.panel1.TabIndex = 11;
            // 
            // lblExit
            // 
            this.lblExit.AutoSize = true;
            this.lblExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblExit.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExit.ForeColor = System.Drawing.Color.White;
            this.lblExit.Location = new System.Drawing.Point(287, 9);
            this.lblExit.Name = "lblExit";
            this.lblExit.Size = new System.Drawing.Size(21, 20);
            this.lblExit.TabIndex = 0;
            this.lblExit.Text = "X";
            this.lblExit.Click += new System.EventHandler(this.lblExit_Click);
            // 
            // checkReg_Password
            // 
            this.checkReg_Password.AutoSize = true;
            this.checkReg_Password.Font = new System.Drawing.Font("Sitka Small", 8F, System.Drawing.FontStyle.Italic);
            this.checkReg_Password.Location = new System.Drawing.Point(172, 432);
            this.checkReg_Password.Name = "checkReg_Password";
            this.checkReg_Password.Size = new System.Drawing.Size(112, 20);
            this.checkReg_Password.TabIndex = 21;
            this.checkReg_Password.Text = "Show Password";
            this.checkReg_Password.UseVisualStyleBackColor = true;
            this.checkReg_Password.CheckedChanged += new System.EventHandler(this.checkReg_Password_CheckedChanged);
            // 
            // btnSignin
            // 
            this.btnSignin.BackColor = System.Drawing.Color.Firebrick;
            this.btnSignin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignin.FlatAppearance.BorderSize = 0;
            this.btnSignin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnSignin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnSignin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignin.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.btnSignin.ForeColor = System.Drawing.Color.White;
            this.btnSignin.Location = new System.Drawing.Point(37, 581);
            this.btnSignin.Name = "btnSignin";
            this.btnSignin.Size = new System.Drawing.Size(247, 29);
            this.btnSignin.TabIndex = 20;
            this.btnSignin.Text = "SIGNIN";
            this.btnSignin.UseVisualStyleBackColor = false;
            this.btnSignin.Click += new System.EventHandler(this.btnSignin_Click);
            // 
            // lblRegister
            // 
            this.lblRegister.AutoSize = true;
            this.lblRegister.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblRegister.Location = new System.Drawing.Point(89, 549);
            this.lblRegister.Name = "lblRegister";
            this.lblRegister.Size = new System.Drawing.Size(126, 20);
            this.lblRegister.TabIndex = 19;
            this.lblRegister.Text = "Register Account";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Firebrick;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(37, 508);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(247, 29);
            this.btnRegister.TabIndex = 18;
            this.btnRegister.Text = "REGISTER";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtReg_Password
            // 
            this.txtReg_Password.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtReg_Password.Location = new System.Drawing.Point(37, 396);
            this.txtReg_Password.Multiline = true;
            this.txtReg_Password.Name = "txtReg_Password";
            this.txtReg_Password.PasswordChar = '*';
            this.txtReg_Password.Size = new System.Drawing.Size(247, 30);
            this.txtReg_Password.TabIndex = 17;
            // 
            // lblReg_Password
            // 
            this.lblReg_Password.AutoSize = true;
            this.lblReg_Password.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblReg_Password.Location = new System.Drawing.Point(12, 373);
            this.lblReg_Password.Name = "lblReg_Password";
            this.lblReg_Password.Size = new System.Drawing.Size(81, 20);
            this.lblReg_Password.TabIndex = 16;
            this.lblReg_Password.Text = "Password:";
            // 
            // txtReg_Username
            // 
            this.txtReg_Username.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtReg_Username.Location = new System.Drawing.Point(37, 325);
            this.txtReg_Username.Multiline = true;
            this.txtReg_Username.Name = "txtReg_Username";
            this.txtReg_Username.Size = new System.Drawing.Size(247, 30);
            this.txtReg_Username.TabIndex = 15;
            // 
            // lblReg_Username
            // 
            this.lblReg_Username.AutoSize = true;
            this.lblReg_Username.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblReg_Username.Location = new System.Drawing.Point(12, 302);
            this.lblReg_Username.Name = "lblReg_Username";
            this.lblReg_Username.Size = new System.Drawing.Size(83, 20);
            this.lblReg_Username.TabIndex = 14;
            this.lblReg_Username.Text = "Username:";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Sitka Small", 13F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.Location = new System.Drawing.Point(66, 193);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(177, 26);
            this.lblWelcome.TabIndex = 13;
            this.lblWelcome.Text = "Registration Form";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(103, 90);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // txtReg_Email
            // 
            this.txtReg_Email.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.txtReg_Email.Location = new System.Drawing.Point(37, 256);
            this.txtReg_Email.Multiline = true;
            this.txtReg_Email.Name = "txtReg_Email";
            this.txtReg_Email.Size = new System.Drawing.Size(247, 30);
            this.txtReg_Email.TabIndex = 23;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Sitka Small", 10F, System.Drawing.FontStyle.Italic);
            this.lblEmail.Location = new System.Drawing.Point(12, 233);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(54, 20);
            this.lblEmail.TabIndex = 22;
            this.lblEmail.Text = "Email:";
            // 
            // frmRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(320, 640);
            this.Controls.Add(this.txtReg_Email);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.checkReg_Password);
            this.Controls.Add(this.btnSignin);
            this.Controls.Add(this.lblRegister);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtReg_Password);
            this.Controls.Add(this.lblReg_Password);
            this.Controls.Add(this.txtReg_Username);
            this.Controls.Add(this.lblReg_Username);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRegister";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblExit;
        private System.Windows.Forms.CheckBox checkReg_Password;
        private System.Windows.Forms.Button btnSignin;
        private System.Windows.Forms.Label lblRegister;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtReg_Password;
        private System.Windows.Forms.Label lblReg_Password;
        private System.Windows.Forms.TextBox txtReg_Username;
        private System.Windows.Forms.Label lblReg_Username;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtReg_Email;
        private System.Windows.Forms.Label lblEmail;
    }
}