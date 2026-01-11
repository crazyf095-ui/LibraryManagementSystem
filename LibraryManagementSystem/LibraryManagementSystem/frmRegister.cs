using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LibraryManagementSystem
{
    public partial class frmRegister : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30");
        public frmRegister()
        {
            InitializeComponent();
        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            frmLogin frmLogin = new frmLogin();
            frmLogin.Show();
            this.Hide();
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkReg_Password_CheckedChanged(object sender, EventArgs e)
        {
            txtReg_Password.PasswordChar = checkReg_Password.Checked ? '\0' : '*';
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReg_Email.Text) || string.IsNullOrWhiteSpace(txtReg_Username.Text) || string.IsNullOrWhiteSpace(txtReg_Password.Text))
            {
                MessageBox.Show("Please fill in all fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                // Check username exists
                string checkUsernameSql = "SELECT COUNT(*) FROM Users WHERE username = @username";
                using (SqlCommand checkCmd = new SqlCommand(checkUsernameSql, connect))
                {
                    checkCmd.Parameters.AddWithValue("@username", txtReg_Username.Text.Trim());
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count >= 1)
                    {
                        MessageBox.Show($"{txtReg_Username.Text.Trim()} is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Insert new user - ensure columns match your database schema (here: email, username, password, registerDate)
                string insertSql = "INSERT INTO Users (email, username, password, registerDate) VALUES (@email, @username, @password, @registerDate)";
                using (SqlCommand insertCmd = new SqlCommand(insertSql, connect))
                {
                    insertCmd.Parameters.AddWithValue("@email", txtReg_Email.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@username", txtReg_Username.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@password", txtReg_Password.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@registerDate", SqlDbType.DateTime).Value = DateTime.Now;

                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registered successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmLogin frmLogin = new frmLogin();
                frmLogin.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to Database: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
        }
    }
}
