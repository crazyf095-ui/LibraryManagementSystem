using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class Dashboard : UserControl
    {
        // Keep path in one place. Consider moving to App.config later.
        private readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30;";

        public Dashboard()
        {
            InitializeComponent();

            displayAB();
            displayIB();
            displayRB();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }

            displayAB();
            displayIB();
            displayRB();
        }

        // Available books — still based on books table
        public void displayAB()
        {
            try
            {
                const string selectData = "SELECT COUNT(id) FROM books WHERE status = @status AND date_delete IS NULL";

                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(selectData, conn))
                {
                    cmd.Parameters.AddWithValue("@status", "Available");
                    conn.Open();

                    object result = cmd.ExecuteScalar();
                    int tempAB = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    dashboard_AB.Text = tempAB.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Issued books — count active issues (no return_date), honoring soft-delete column if present
        public void displayIB()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Detect whether table uses 'date_delete' or 'data_delete' (keeps parity with DataIssueBooks)
                    string deleteColumn = null;
                    using (var colCmd = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS " +
                        "WHERE TABLE_NAME = 'issues' AND COLUMN_NAME IN ('date_delete','data_delete')", conn))
                    using (var colReader = colCmd.ExecuteReader())
                    {
                        if (colReader.Read())
                            deleteColumn = colReader.GetString(0);
                    }

                    // Build the count query. Use the same filtering approach as DataIssueBooks:
                    // only consider rows that are not soft-deleted and have no return_date.
                    var sql = "SELECT COUNT(id) FROM issues WHERE return_date IS NULL";
                    if (!string.IsNullOrEmpty(deleteColumn))
                    {
                        sql += " AND " + deleteColumn + " IS NULL";
                    }

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        int tempIB = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                        dashboard_IB.Text = tempIB.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Returned books — count issues with a return_date
        public void displayRB()
        {
            try
            {
                const string selectData = "SELECT COUNT(id) FROM issues WHERE return_date IS NOT NULL";

                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(selectData, conn))
                {
                    conn.Open();

                    object result = cmd.ExecuteScalar();
                    int tempRB = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    dashboard_RB.Text = tempRB.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
