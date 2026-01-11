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
using System.IO;

namespace LibraryManagementSystem
{
    public partial class IssueBooks : UserControl
    {
        // Consider moving connection string to configuration later.
        private readonly SqlConnection connect = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30;");

        // Guard to prevent handlers firing while controls are being populated.
        private bool _isLoading = false;

        public event EventHandler BooksChanged;

        public IssueBooks()
        {
            InitializeComponent();

            _isLoading = true;
            try
            {
                DataBookTitle();
                displayBookIssuedData();
            }
            finally
            {
                _isLoading = false;
            }
        }

        public void displayBookIssuedData()
        {
            DataIssueBooks dib = new DataIssueBooks();
            List<DataIssueBooks> listData = dib.ReturnIssueBooksData();

            dataGridView1.DataSource = listData;

            // Prevent default selection so details don't show until user clicks a row
            try
            {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
            catch { }
        }


        private void lblBook_issued_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Stronger validation
            if (string.IsNullOrWhiteSpace(txtIssue_id.Text)
                || string.IsNullOrWhiteSpace(txtName.Text)
                || string.IsNullOrWhiteSpace(txtContact_no.Text)
                || string.IsNullOrWhiteSpace(txtEmail.Text)
                || cmbBook_title.SelectedIndex == -1
                || string.IsNullOrWhiteSpace(cmbAuthor.Text)
                || cmbStatus.SelectedIndex == -1
                || picBoxIssued.Tag == null // we store image path in Tag when loading
                )
            {
                MessageBox.Show("Please fill all required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                DateTime today = DateTime.Today;


                string insertData = "INSERT INTO issues " +
                    "(issue_id, name, contact_no, email, book_title, author, image, status, issue_date, return_date, date_insert, date_update, date_delete) " +
                    "VALUES(@issueID, @name, @contact_no, @email, @booktitle, @author, @image, @status, @issuedate, @returndate, @dateinsert, @dateupdate, NULL)";

                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                {
                    // Parameter names must match the SQL above (including @)
                    cmd.Parameters.AddWithValue("@issueID", txtIssue_id.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@contact_no", txtContact_no.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@booktitle", cmbBook_title.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", cmbAuthor.Text.Trim());

                    // store image path (string) rather than control.Location or Image object.
                    var imagePath = picBoxIssued.Tag as string ?? string.Empty;
                    cmd.Parameters.AddWithValue("@image", imagePath);

                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text.Trim());
                    cmd.Parameters.AddWithValue("@issuedate", dtpIssue.Value);

                    // Important: when issuing, return_date should be NULL (no return yet).
                    cmd.Parameters.AddWithValue("@returndate", DBNull.Value);

                    cmd.Parameters.AddWithValue("@dateinsert", today);
                    cmd.Parameters.AddWithValue("@dateupdate", today);

                    cmd.ExecuteNonQuery();
                }

                // Also update the books table status for the selected book id (mark as Issued)
                try
                {
                    int bookId = 0;
                    if (cmbBook_title.SelectedValue != null)
                        int.TryParse(cmbBook_title.SelectedValue.ToString(), out bookId);

                    if (bookId > 0)
                    {
                        using (var upd = new SqlCommand("UPDATE books SET status = @status WHERE id = @id", connect))
                        {
                            upd.Parameters.AddWithValue("@status", "Issued");
                            upd.Parameters.AddWithValue("@id", bookId);
                            upd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // fallback: update by title+author (less precise)
                        using (var upd = new SqlCommand("UPDATE books SET status = @status WHERE book_title = @title AND author = @author AND date_delete IS NULL", connect))
                        {
                            upd.Parameters.AddWithValue("@status", "Issued");
                            upd.Parameters.AddWithValue("@title", cmbBook_title.Text.Trim());
                            upd.Parameters.AddWithValue("@author", cmbAuthor.Text.Trim());
                            upd.ExecuteNonQuery();
                        }
                    }
                }
                catch
                {
                    // Non-fatal: continue but we should still refresh counts
                }

                displayBookIssuedData();

                MessageBox.Show("Issued successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                clearFields();

                // Notify dashboard/frmMain
                BooksChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
        }

        public void clearFields()
        {
            txtIssue_id.Text = "";
            txtName.Text = "";
            txtContact_no.Text = "";
            txtEmail.Text = "";
            cmbBook_title.SelectedIndex = -1;
            cmbAuthor.SelectedIndex = -1;
            // Reset date pickers to today (cannot assign null)
            dtpIssue.Value = DateTime.Today;
            dtpReturn.Value = DateTime.Today;
            cmbStatus.SelectedIndex = -1;

            if (picBoxIssued.Image != null)
            {
                var old = picBoxIssued.Image;
                picBoxIssued.Image = null;
                old.Dispose();
            }

            // Clear stored image path
            picBoxIssued.Tag = null;
        }

        public void DataBookTitle()
        {
            _isLoading = true;
            try
            {
                // Ensure connection is opened before using the command/adapter.
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                string selectData = "SELECT id, book_title FROM books WHERE status = 'Available' AND date_delete IS NULL";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbBook_title.DataSource = table;
                    cmbBook_title.DisplayMember = "book_title";
                    cmbBook_title.ValueMember = "id";

                    // Clear selection after binding; SelectedIndexChanged is guarded by _isLoading.
                    cmbBook_title.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load book titles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();

                _isLoading = false;
            }
        }

        private void cmbBook_title_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Prevent handling while populating.
            if (_isLoading)
                return;

            // Guard: ensure a proper value is selected.
            if (cmbBook_title.SelectedValue == null)
                return;

            int selectID;
            // SelectedValue can be a DataRowView or other; use TryParse on ToString.
            if (!int.TryParse(cmbBook_title.SelectedValue.ToString(), out selectID))
                return;

            try
            {
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                string selectData = "SELECT author, image FROM books WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = selectID;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count > 0)
                        {
                            var authorObj = table.Rows[0]["author"];
                            cmbAuthor.Text = authorObj == DBNull.Value ? string.Empty : authorObj.ToString();

                            var imageObj = table.Rows[0]["image"];
                            string imagePath = imageObj == DBNull.Value ? string.Empty : imageObj.ToString();

                            // Dispose previous image to avoid memory leaks.
                            if (picBoxIssued.Image != null)
                            {
                                var old = picBoxIssued.Image;
                                picBoxIssued.Image = null;
                                old.Dispose();
                            }

                            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                            {
                                try
                                {
                                    // Load image into memory to avoid locking the file on disk.
                                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                                    using (var img = Image.FromStream(fs))
                                    {
                                        // Make a copy so the underlying stream can be closed.
                                        picBoxIssued.Image = new Bitmap(img);
                                    }

                                    // Store image path for later use (insert) so we don't rely on control state.
                                    picBoxIssued.Tag = imagePath;
                                }
                                catch (Exception imgEx)
                                {
                                    // Log or show a concise message; don't crash the UI.
                                    MessageBox.Show("Failed to load book image: " + imgEx.Message, "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    picBoxIssued.Image = null;
                                    picBoxIssued.Tag = null;
                                }
                            }
                            else
                            {
                                picBoxIssued.Image = null;
                                picBoxIssued.Tag = null;
                            }
                        }
                        else
                        {
                            cmbAuthor.Text = string.Empty;
                            if (picBoxIssued.Image != null)
                            {
                                var old = picBoxIssued.Image;
                                picBoxIssued.Image = null;
                                old.Dispose();
                            }
                            picBoxIssued.Tag = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving book details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header clicks or invalid rows
            if (e.RowIndex < 0)
                return;

            var row = dataGridView1.Rows[e.RowIndex];
            var item = row.DataBoundItem as DataIssueBooks;
            if (item == null)
                return;

            // Prevent other handlers (like cmbBook_title_SelectedIndexChanged) from running while we populate controls.
            _isLoading = true;
            try
            {
                // Text fields
                txtIssue_id.Text = item.IssueID ?? string.Empty;
                txtName.Text = item.Name ?? string.Empty;
                txtContact_no.Text = item.Contact ?? string.Empty;
                txtEmail.Text = item.Email ?? string.Empty;

                // Book title: try to select matching item in the bound combo. If not found, clear selection and set text.
                int bookIndex = cmbBook_title.FindStringExact(item.BookTitle ?? string.Empty);
                if (bookIndex >= 0)
                {
                    cmbBook_title.SelectedIndex = bookIndex;
                }
                else
                {
                    cmbBook_title.SelectedIndex = -1;
                    cmbBook_title.Text = item.BookTitle ?? string.Empty;
                }

                // Author (DataIssueBooks contains author text)
                cmbAuthor.Text = item.Author ?? string.Empty;

                // Status: select matching item if present, otherwise set text.
                int statusIndex = cmbStatus.FindStringExact(item.Status ?? string.Empty);
                if (statusIndex >= 0)
                    cmbStatus.SelectedIndex = statusIndex;
                else
                {
                    cmbStatus.SelectedIndex = -1;
                    cmbStatus.Text = item.Status ?? string.Empty;
                }

                // Dates: DataIssueBooks provides date strings in yyyy-MM-dd format where available.
                DateTime parsed;
                if (DateTime.TryParse(item.DateIssue, out parsed))
                    dtpIssue.Value = parsed;
                else
                    dtpIssue.Value = DateTime.Today;

                if (DateTime.TryParse(item.DateReturn, out parsed))
                    dtpReturn.Value = parsed;
                else
                    dtpReturn.Value = DateTime.Today;

                // Image: dispose previous image, then load a copy from disk if path exists.
                if (picBoxIssued.Image != null)
                {
                    var old = picBoxIssued.Image;
                    picBoxIssued.Image = null;
                    old.Dispose();
                }

                picBoxIssued.Tag = null;

                var imagePath = item.Image ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    try
                    {
                        using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var img = Image.FromStream(fs))
                        {
                            picBoxIssued.Image = new Bitmap(img);
                        }
                        picBoxIssued.Tag = imagePath;
                    }
                    catch (Exception imgEx)
                    {
                        // Non-fatal: show concise warning and clear image state.
                        MessageBox.Show("Failed to load image: " + imgEx.Message, "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        picBoxIssued.Image = null;
                        picBoxIssued.Tag = null;
                    }
                }
                else
                {
                    picBoxIssued.Image = null;
                    picBoxIssued.Tag = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error populating fields: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected in the grid and we can get its backing item
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a record from the list to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = dataGridView1.CurrentRow.DataBoundItem as DataIssueBooks;
            if (selected == null || selected.ID == 0)
            {
                MessageBox.Show("The selected record is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Basic validation (match Add behavior)
            if (string.IsNullOrWhiteSpace(txtIssue_id.Text)
                || string.IsNullOrWhiteSpace(txtName.Text)
                || string.IsNullOrWhiteSpace(txtContact_no.Text)
                || string.IsNullOrWhiteSpace(txtEmail.Text)
                || cmbBook_title.SelectedIndex == -1
                || string.IsNullOrWhiteSpace(cmbAuthor.Text)
                || cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                string updateSql = "UPDATE issues SET " +
                                   "issue_id = @issueID, " +
                                   "name = @name, " +
                                   "contact_no = @contact_no, " +
                                   "email = @email, " +
                                   "book_title = @booktitle, " +
                                   "author = @author, " +
                                   "image = @image, " +
                                   "status = @status, " +
                                   "issue_date = @issuedate, " +
                                   "return_date = @returndate " +
                                   "WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(updateSql, connect))
                {
                    cmd.Parameters.AddWithValue("@issueID", txtIssue_id.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@contact_no", txtContact_no.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@booktitle", cmbBook_title.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", cmbAuthor.Text.Trim());

                    var imagePath = picBoxIssued.Tag as string ?? string.Empty;
                    cmd.Parameters.AddWithValue("@image", imagePath);

                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text.Trim());
                    cmd.Parameters.AddWithValue("@issuedate", dtpIssue.Value);
                    // For updates, allow dtpReturn to set return_date
                    cmd.Parameters.AddWithValue("@returndate", (object) (dtpReturn.Value == DateTime.Today ? DBNull.Value : (object)dtpReturn.Value));

                    cmd.Parameters.AddWithValue("@id", selected.ID);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        displayBookIssuedData();
                        MessageBox.Show("Record updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clearFields();
                        BooksChanged?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        MessageBox.Show("No rows were updated. The record may have been removed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a record to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = dataGridView1.CurrentRow.DataBoundItem as DataIssueBooks;
            if (selected == null || selected.ID == 0)
            {
                MessageBox.Show("The selected record is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete the selected record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            try
            {
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                // Prefer soft-delete: set date_delete (or data_delete if schema has that misspelling) to today.
                string deleteColumn = null;
                using (var colCmd = new SqlCommand(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS " +
                    "WHERE TABLE_NAME = 'issues' AND COLUMN_NAME IN ('date_delete','data_delete')", connect))
                using (var colReader = colCmd.ExecuteReader())
                {
                    if (colReader.Read())
                        deleteColumn = colReader.GetString(0);
                }

                int affected = 0;
                if (!string.IsNullOrEmpty(deleteColumn))
                {
                    string updateSql = $"UPDATE issues SET {deleteColumn} = @date WHERE id = @id";
                    using (SqlCommand cmd = new SqlCommand(updateSql, connect))
                    {
                        cmd.Parameters.AddWithValue("@date", DateTime.Today);
                        cmd.Parameters.AddWithValue("@id", selected.ID);
                        affected = cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Fallback: perform hard delete if no soft-delete column exists.
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM issues WHERE id = @id", connect))
                    {
                        cmd.Parameters.AddWithValue("@id", selected.ID);
                        affected = cmd.ExecuteNonQuery();
                    }
                }

                if (affected > 0)
                {
                    // Update books status back to Available (best-effort by title+author)
                    try
                    {
                        using (var upd = new SqlCommand("UPDATE books SET status = @status WHERE book_title = @title AND author = @author AND date_delete IS NULL", connect))
                        {
                            upd.Parameters.AddWithValue("@status", "Available");
                            upd.Parameters.AddWithValue("@title", selected.BookTitle ?? string.Empty);
                            upd.Parameters.AddWithValue("@author", selected.Author ?? string.Empty);
                            upd.ExecuteNonQuery();
                        }
                    }
                    catch
                    {
                        // ignore book status update errors (non-fatal)
                    }

                    displayBookIssuedData();
                    MessageBox.Show("Record deleted successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearFields();
                    BooksChanged?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("No rows were deleted. The record may have been removed already.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
        }

        private void RaiseBooksChanged()
        {
            BooksChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
