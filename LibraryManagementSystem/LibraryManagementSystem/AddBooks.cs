using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;

namespace LibraryManagementSystem
{
    public partial class AddBooks : UserControl
    {
        SqlConnection connect = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30;");

        // Store images under the application's folder in a Books_Directory subfolder.
        private readonly string imagesBaseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Books_Directory");

        // Keep the selected image source path separate from the PictureBox to avoid file locks.
        private string selectedImagePath;

        // Notify frmMain/dashboard when books change
        public event EventHandler BooksChanged;

        public AddBooks()
        {
            InitializeComponent();

            displayBooks();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                // Marshal the call to the UI thread, then return so the UI-thread invocation runs the method body.
                Invoke(new MethodInvoker(refreshData));
                return;
            }

            // Refresh the books listing on the UI thread
            displayBooks();
        }

        private void btnAddBook__Import_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        selectedImagePath = dialog.FileName;
                        SetPictureBoxImageFromFile(selectedImagePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddBook_Book_add_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(selectedImagePath)
                || string.IsNullOrWhiteSpace(txtAddBook_title.Text)
                || string.IsNullOrWhiteSpace(txtAddBook_Author.Text)
                || string.IsNullOrWhiteSpace(cbAddBook_Status.Text))
            {
                MessageBox.Show("Please fill all required fields and select an image.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DateTime now = DateTime.Now;

                const string insertData = "INSERT INTO books (book_title, author, published_date, status, image, date_insert) " +
                                          "VALUES (@book_title, @author, @published_date, @status, @image, @dateInsert)";

                // Ensure base directory exists
                if (!Directory.Exists(imagesBaseDir))
                    Directory.CreateDirectory(imagesBaseDir);

                // Build safe filename (use original extension)
                string title = SanitizeFileName(txtAddBook_title.Text.Trim());
                string author = SanitizeFileName(txtAddBook_Author.Text.Trim());
                string timestamp = now.ToString("yyyyMMddHHmmss");
                string extension = Path.GetExtension(selectedImagePath) ?? ".jpg";
                string fileName = $"{title}_{author}_{timestamp}{extension}";
                string destPath = Path.Combine(imagesBaseDir, fileName);

                // Copy image to app folder (overwrite if exists)
                File.Copy(selectedImagePath, destPath, true);

                connect.Open();
                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                {
                    cmd.Parameters.AddWithValue("@book_title", txtAddBook_title.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", txtAddBook_Author.Text.Trim());
                    cmd.Parameters.AddWithValue("@published_date", DTPAddBook_Publisher.Value);
                    cmd.Parameters.AddWithValue("@status", cbAddBook_Status.Text.Trim());
                    cmd.Parameters.AddWithValue("@image", destPath);
                    cmd.Parameters.AddWithValue("@dateInsert", now);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        // Refresh grid and notify subscribers
                        displayBooks();
                        BooksChanged?.Invoke(this, EventArgs.Empty);

                        MessageBox.Show("Added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // clear inputs                    
                        clearFields();
                    }
                    else
                    {
                        MessageBox.Show("No row was inserted.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State != ConnectionState.Closed)
                    connect.Close();
            }
        }

        private static string SanitizeFileName(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            char[] invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(input.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
            return cleaned;
        }

        public void clearFields()
        {
            txtAddBook_title.Text = "";
            txtAddBook_Author.Text = "";
            DTPAddBook_Publisher.Value = DateTime.Today;
            cbAddBook_Status.SelectedIndex = -1;
            picAddBook.Image = null;
            selectedImagePath = null;
        }
        public void displayBooks()
        {
            DataAddBooks dab = new DataAddBooks();
            var listData = dab.addBooksData();

            // Ensure the grid will generate columns from the bound objects and refresh cleanly
            dgvAddBook.AutoGenerateColumns = true;
            dgvAddBook.DataSource = null;

            var bs = new BindingSource();
            bs.DataSource = listData;
            dgvAddBook.DataSource = bs;

            // Prevent a default selection so details don't populate until user clicks
            try
            {
                dgvAddBook.ClearSelection();
                dgvAddBook.CurrentCell = null;
            }
            catch { /* ignore grid states that don't allow clearing */ }

            dgvAddBook.Refresh();
        }

        private int bookID = 0;
        private void dgvAddBook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure a valid row was clicked
            if (e.RowIndex < 0 || e.RowIndex >= dgvAddBook.Rows.Count)
                return;

            DataGridViewRow row = dgvAddBook.Rows[e.RowIndex];

            // Resolve id (try column name 'id' first, fallback to index 0)
            object idVal = GetCellValue(row, "id", 0);
            if (idVal == null || idVal == DBNull.Value)
            {
                bookID = 0;
            }
            else
            {
                int parsedId;
                if (int.TryParse(idVal.ToString(), out parsedId))
                    bookID = parsedId;
                else
                    bookID = 0;
            }

            // Title and author (prefer named columns, fallback indices)
            txtAddBook_title.Text = GetCellString(row, "book_title", 1);
            txtAddBook_Author.Text = GetCellString(row, "author", 2);

            // Published date
            object pubVal = GetCellValue(row, "published_date", 3);
            DateTime parsedDate;
            if (pubVal != null && pubVal != DBNull.Value && DateTime.TryParse(pubVal.ToString(), out parsedDate))
                DTPAddBook_Publisher.Value = parsedDate;
            else
                DTPAddBook_Publisher.Value = DateTime.Today;

            // Image path (safe)
            object imageObj = GetCellValue(row, "image", 4);
            string imagePath = (imageObj == null || imageObj == DBNull.Value) ? null : imageObj.ToString();

            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                SetPictureBoxImageFromFile(imagePath);
                selectedImagePath = imagePath;
            }
            else
            {
                picAddBook.Image = null;
                picAddBook.ImageLocation = null;
                selectedImagePath = null;
            }

            // Status column (try named 'status', fallback index 5)
            object statusObj = GetCellValue(row, "status", 5);
            if (statusObj != null && statusObj != DBNull.Value)
                cbAddBook_Status.Text = statusObj.ToString();
            else
                cbAddBook_Status.SelectedIndex = -1;
        }

        // Helper: return a cell's value by column name if present, otherwise fallback to index
        private object GetCellValue(DataGridViewRow row, string columnName, int fallbackIndex)
        {
            if (!string.IsNullOrEmpty(columnName))
            {
                var col = dgvAddBook.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Name == columnName || c.DataPropertyName == columnName);
                if (col != null && row.Cells.Count > col.Index)
                    return row.Cells[col.Index].Value;
            }

            if (row.Cells.Count > fallbackIndex)
                return row.Cells[fallbackIndex].Value;

            return null;
        }

        // Helper: get a string safely from a cell (returns empty string for null/DB null)
        private string GetCellString(DataGridViewRow row, string columnName, int fallbackIndex)
        {
            var val = GetCellValue(row, columnName, fallbackIndex);
            if (val == null || val == DBNull.Value)
                return string.Empty;
            return val.ToString();
        }

        // Load image safely into PictureBox (avoids locking the source file)
        private void SetPictureBoxImageFromFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                picAddBook.Image = null;
                picAddBook.ImageLocation = null;
                return;
            }

            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(fs))
                {
                    // Create a copy so the original file is not locked by the Image object
                    picAddBook.Image = new Bitmap(img);
                    picAddBook.ImageLocation = null;
                }
            }
            catch
            {
                picAddBook.Image = null;
                picAddBook.ImageLocation = null;
            }
        }

        private void btnAddBook_Book_clear_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void btnAddBook_Book_update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddBook_title.Text)
                || string.IsNullOrWhiteSpace(txtAddBook_Author.Text)
                || string.IsNullOrWhiteSpace(cbAddBook_Status.Text))
            {
                MessageBox.Show("Please fill all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bookID == 0)
            {
                MessageBox.Show("Please select a book to update.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult check = MessageBox.Show("Are you sure you want to update Book ID: " + bookID + "?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check != DialogResult.Yes)
            {
                MessageBox.Show("Cancelled.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Ensure base directory exists if we may copy an image
                if (!Directory.Exists(imagesBaseDir))
                    Directory.CreateDirectory(imagesBaseDir);

                // If a new image is selected and exists, copy it and set imagePath; otherwise, don't update image column.
                string newImagePath = null;
                if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
                {
                    DateTime now = DateTime.Now;
                    string title = SanitizeFileName(txtAddBook_title.Text.Trim());
                    string author = SanitizeFileName(txtAddBook_Author.Text.Trim());
                    string timestamp = now.ToString("yyyyMMddHHmmss");
                    string extension = Path.GetExtension(selectedImagePath) ?? ".jpg";
                    string fileName = $"{title}_{author}_{timestamp}{extension}";
                    newImagePath = Path.Combine(imagesBaseDir, fileName);
                    File.Copy(selectedImagePath, newImagePath, true);
                }

                // Build SQL based on whether image needs updating
                string updateSql;
                if (!string.IsNullOrEmpty(newImagePath))
                {
                    updateSql = "UPDATE books SET book_title = @book_title, author = @author, published_date = @published_date, status = @status, image = @image, date_update = @dateUpdate WHERE id = @id";
                }
                else
                {
                    updateSql = "UPDATE books SET book_title = @book_title, author = @author, published_date = @published_date, status = @status, date_update = @dateUpdate WHERE id = @id";
                }

                connect.Open();
                using (SqlCommand cmd = new SqlCommand(updateSql, connect))
                {
                    cmd.Parameters.AddWithValue("@book_title", txtAddBook_title.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", txtAddBook_Author.Text.Trim());
                    cmd.Parameters.AddWithValue("@published_date", DTPAddBook_Publisher.Value);
                    cmd.Parameters.AddWithValue("@status", cbAddBook_Status.Text.Trim());
                    cmd.Parameters.AddWithValue("@dateUpdate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@id", bookID);

                    if (!string.IsNullOrEmpty(newImagePath))
                        cmd.Parameters.AddWithValue("@image", newImagePath);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        // Refresh grid and notify subscribers
                        displayBooks();
                        BooksChanged?.Invoke(this, EventArgs.Empty);

                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clearFields();
                    }
                    else
                    {
                        MessageBox.Show("No rows were updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State != ConnectionState.Closed)
                    connect.Close();
            }
        }

        private void btnAddBook_Book_delete_Click(object sender, EventArgs e)
        {
            if (bookID == 0)
            {
                MessageBox.Show("Please select a book to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete Book ID: " + bookID + "?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                MessageBox.Show("Cancelled.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                connect.Open();

                // First, read the image path so we can remove the file after deleting the DB row
                string selectImageSql = "SELECT image FROM books WHERE id = @id";
                string imagePath = null;
                using (SqlCommand cmd = new SqlCommand(selectImageSql, connect))
                {
                    cmd.Parameters.AddWithValue("@id", bookID);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        imagePath = result.ToString();
                }

                // Delete the DB record
                string deleteSql = "DELETE FROM books WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(deleteSql, connect))
                {
                    cmd.Parameters.AddWithValue("@id", bookID);
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        // Attempt to remove the file if it exists and is inside the app images directory
                        try
                        {
                            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                            {
                                // only delete files that are under the application's Books_Directory to avoid accidental deletes
                                string fullImagePath = Path.GetFullPath(imagePath);
                                string fullBase = Path.GetFullPath(imagesBaseDir);

                                if (fullImagePath.StartsWith(fullBase, StringComparison.OrdinalIgnoreCase))
                                {
                                    File.Delete(fullImagePath);
                                }
                            }
                        }
                        catch
                        {
                            // ignore file deletion errors; DB row already removed
                        }

                        displayBooks();
                        BooksChanged?.Invoke(this, EventArgs.Empty);

                        MessageBox.Show("Deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clearFields();
                        bookID = 0;
                    }
                    else
                    {
                        MessageBox.Show("No record was deleted. It may have been removed already.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State != ConnectionState.Closed)
                    connect.Close();
            }
        }
    }
}

