using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Data.SqlClient;

namespace LibraryManagementSystem
{
    public partial class ReturnBooks : UserControl
    {
        // stores the currently selected issue row (set on dgv click)
        private DataIssueBooks _selectedIssue;

        public event EventHandler BooksChanged;

        public ReturnBooks()
        {
            InitializeComponent();

            displayIssuedBooksDate();
        }

        public void refreshData() 
        {
            if (InvokeRequired) 
            {
                // Marshal back to UI thread correctly
                Invoke(new MethodInvoker(refreshData));
                return;
            }

            displayIssuedBooksDate();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            // Validate selection
            if (_selectedIssue == null)
            {
                MessageBox.Show("Please select an issued book row before returning.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Prefer numeric primary key if available, otherwise fall back to issue id
            if (_selectedIssue.ID == 0 && string.IsNullOrWhiteSpace(_selectedIssue.IssueID))
            {
                MessageBox.Show("Selected row does not contain an identifier that can be returned.", "Invalid selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm with user
            var title = string.IsNullOrWhiteSpace(_selectedIssue.BookTitle) ? _selectedIssue.IssueID : _selectedIssue.BookTitle;
            var confirm = MessageBox.Show($"Mark \"{title}\" as returned?", "Confirm return", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            // Connection string duplicated from DataIssueBooks.cs to perform the update.
            // Keep consistent with DataIssueBooks; consider centralizing into config later.
            var connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30;";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Detect whether table uses 'date_delete' or 'data_delete' (same pattern as Read method)
                    string deleteColumn = null;
                    using (var colCmd = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS " +
                        "WHERE TABLE_NAME = 'issues' AND COLUMN_NAME IN ('date_delete','data_delete')", conn))
                    using (var colReader = colCmd.ExecuteReader())
                    {
                        if (colReader.Read())
                            deleteColumn = colReader.GetString(0);
                    }

                    // Build update statement: set return_date and status; if delete column exists, set it to now so the row is excluded by ReturnIssueBooksData
                    var sb = new StringBuilder();
                    sb.Append("UPDATE issues SET return_date = @returnDate, status = @status");
                    if (!string.IsNullOrEmpty(deleteColumn))
                    {
                        sb.Append(", ");
                        sb.Append(deleteColumn);
                        sb.Append(" = @now");
                    }

                    if (_selectedIssue.ID > 0)
                        sb.Append(" WHERE id = @id");
                    else
                        sb.Append(" WHERE issue_id = @issueId");

                    using (var cmd = new SqlCommand(sb.ToString(), conn))
                    {
                        var now = DateTime.Now;
                        cmd.Parameters.AddWithValue("@returnDate", now);
                        cmd.Parameters.AddWithValue("@status", "Returned");
                        if (!string.IsNullOrEmpty(deleteColumn))
                            cmd.Parameters.AddWithValue("@now", now);

                        if (_selectedIssue.ID > 0)
                            cmd.Parameters.AddWithValue("@id", _selectedIssue.ID);
                        else
                            cmd.Parameters.AddWithValue("@issueId", _selectedIssue.IssueID);

                        var rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            // Update books.status back to Available (best-effort using title+author)
                            try
                            {
                                using (var upd = new SqlCommand("UPDATE books SET status = @status WHERE book_title = @title AND author = @author AND date_delete IS NULL", conn))
                                {
                                    upd.Parameters.AddWithValue("@status", "Available");
                                    upd.Parameters.AddWithValue("@title", _selectedIssue.BookTitle ?? string.Empty);
                                    upd.Parameters.AddWithValue("@author", _selectedIssue.Author ?? string.Empty);
                                    upd.ExecuteNonQuery();
                                }
                            }
                            catch
                            {
                                // ignore non-fatal failures
                            }

                            MessageBox.Show("Book marked as returned.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // notify dashboard/frmMain
                            BooksChanged?.Invoke(this, EventArgs.Empty);
                        }
                        else
                        {
                            MessageBox.Show("No rows were updated. The record may no longer exist.", "Not updated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                // Refresh the grid and clear selection/UI
                displayIssuedBooksDate();
                _selectedIssue = null;
                try { btnReturn.Enabled = false; } catch { }
                SetControlTextIfExists("txtIssueId", string.Empty);
                SetControlTextIfExists("txtName", string.Empty);
                SetControlTextIfExists("txtContact", string.Empty);
                SetControlTextIfExists("txtEmail", string.Empty);
                SetControlTextIfExists("txtBookTitle", string.Empty);
                SetControlTextIfExists("txtAuthor", string.Empty);
                SetControlTextIfExists("txtDateIssue", string.Empty);
                SetControlTextIfExists("txtDateReturn", string.Empty);
                SetControlTextIfExists("txtStatus", string.Empty);

                var pb = FindControlRecursive(this, "pbImage") as PictureBox
                         ?? FindControlRecursive(this, "pictureBoxImage") as PictureBox;
                if (pb != null)
                    pb.Image = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReturnBooks.btnReturn_Click error: " + ex);
                MessageBox.Show("Failed to mark book as returned. See Output for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void displayIssuedBooksDate() 
        {
            try
            {
                var dib = new DataIssueBooks();
                var listData = dib.ReturnIssueBooksData() ?? new List<DataIssueBooks>();

                // If designer columns already exist, try to map them to model properties automatically.
                // Normalizes column Name/Header and sets DataPropertyName to one of the DataIssueBooks properties.
                if (dgvReturn.Columns != null && dgvReturn.Columns.Count > 0)
                {
                    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        // id / id variants
                        { "id", "ID" },

                        // issue id variants
                        { "issueid", "IssueID" }, { "issue_id", "IssueID" }, { "issue id", "IssueID" },

                        // person
                        { "name", "Name" },
                        { "contact", "Contact" }, { "contactno", "Contact" }, { "contact_no", "Contact" },

                        // email
                        { "email", "Email" },

                        // book
                        { "booktitle", "BookTitle" }, { "book_title", "BookTitle" }, { "book title", "BookTitle" },

                        // author / image
                        { "author", "Author" },
                        { "image", "Image" },

                        // dates
                        { "issuedate", "DateIssue" }, { "issue_date", "DateIssue" }, { "dateissue", "DateIssue" },
                        { "returndate", "DateReturn" }, { "return_date", "DateReturn" }, { "datereturn", "DateReturn" },

                        // status
                        { "status", "Status" }
                    };

                    foreach (DataGridViewColumn col in dgvReturn.Columns)
                    {
                        try
                        {
                            // pick the best identifier available (Name then HeaderText then existing DataPropertyName)
                            var raw = !string.IsNullOrWhiteSpace(col.Name) ? col.Name :
                                      !string.IsNullOrWhiteSpace(col.HeaderText) ? col.HeaderText :
                                      col.DataPropertyName;

                            if (string.IsNullOrWhiteSpace(raw))
                                continue;

                            // normalize: remove spaces/underscores/hyphens and lowercase
                            var normalized = raw.Replace(" ", "")
                                                 .Replace("_", "")
                                                 .Replace("-", "")
                                                 .ToLowerInvariant();

                            if (map.TryGetValue(normalized, out var propName))
                            {
                                col.DataPropertyName = propName;
                            }
                        }
                        catch
                        {
                            // ignore mapping errors for individual columns
                        }
                    }

                    dgvReturn.AutoGenerateColumns = false; // keep designer columns only
                }
                else
                {
                    // No designer columns -> generate columns automatically from the model
                    dgvReturn.AutoGenerateColumns = true;
                }

                dgvReturn.DataSource = listData;

                // Prevent default selection so details don't populate until user clicks
                try
                {
                    dgvReturn.ClearSelection();
                    dgvReturn.CurrentCell = null;
                }
                catch { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReturnBooks.displayIssuedBooksDate error: " + ex);
                MessageBox.Show("Failed to load issued books data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvReturn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header clicks or invalid rows
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                var row = dgvReturn.Rows[e.RowIndex];

                // Prefer DataBoundItem (when grid is bound to a list)
                var dto = row.DataBoundItem as DataIssueBooks;
                if (dto == null)
                {
                    // Fallback: build from cells using common column names/data properties (defensive)
                    dto = new DataIssueBooks
                    {
                        ID = ParseIntSafe(GetCellValue(row, "id")),
                        IssueID = GetCellValue(row, "issue_id"),
                        Name = GetCellValue(row, "name"),
                        Contact = GetCellValue(row, "contact_no"),
                        Email = GetCellValue(row, "email"),
                        BookTitle = GetCellValue(row, "book_title"),
                        Author = GetCellValue(row, "author"),
                        Image = GetCellValue(row, "image"),
                        DateIssue = GetCellValue(row, "issue_date"),
                        DateReturn = GetCellValue(row, "return_date"),
                        Status = GetCellValue(row, "status")
                    };
                }

                _selectedIssue = dto;

                // Enable return button if it exists
                try
                {
                    btnReturn.Enabled = true;
                }
                catch
                {
                    // btnReturn may be missing in some layouts; ignore
                }

                // Populate common UI controls (try both camelCase and underscore names used in designer)
                SetControlTextIfAny(new[] { "txtIssueId", "txtIssue_id" }, dto.IssueID);
                SetControlTextIfAny(new[] { "txtName", "txtIssue_name" }, dto.Name);
                SetControlTextIfAny(new[] { "txtContact", "txtIssue_contact", "txtContactNo", "txtContact_No" }, dto.Contact);
                SetControlTextIfAny(new[] { "txtEmail", "txtIssue_email" }, dto.Email);
                SetControlTextIfAny(new[] { "txtBookTitle", "txtBook_title" }, dto.BookTitle);
                SetControlTextIfAny(new[] { "txtAuthor" }, dto.Author);
                SetControlTextIfAny(new[] { "txtDateIssue", "txtDate_Issue" }, dto.DateIssue);
                SetControlTextIfAny(new[] { "txtDateReturn", "txtDate_Return" }, dto.DateReturn);
                SetControlTextIfAny(new[] { "txtStatus" }, dto.Status);

                // Set DateTimePicker if present (designer uses dtpIssue)
                try
                {
                    var dp = FindControlRecursive(this, "dtpIssue") as DateTimePicker;
                    if (dp == null)
                        dp = FindControlRecursive(this, "dateTimePickerIssue") as DateTimePicker;

                    if (dp != null)
                    {
                        if (!string.IsNullOrWhiteSpace(dto.DateIssue) && DateTime.TryParse(dto.DateIssue, out var dt))
                            dp.Value = dt;
                        else
                        {
                            // If there is no valid date, leave as default or set to Today:
                            // dp.Value = DateTime.Today;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("ReturnBooks.dgvReturn_CellClick date set error: " + ex);
                }

                // If there's a picture box named pbImage, pictureBoxImage or picBoxIssued, set its Image
                var pb = FindControlRecursive(this, "pbImage") as PictureBox
                         ?? FindControlRecursive(this, "pictureBoxImage") as PictureBox
                         ?? FindControlRecursive(this, "picBoxIssued") as PictureBox;
                if (pb != null)
                {
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(dto.Image))
                        {
                            // b64: prefix used by DataIssueBooks when image column is varbinary
                            if (dto.Image.StartsWith("b64:", StringComparison.OrdinalIgnoreCase))
                            {
                                var b64 = dto.Image.Substring(4);
                                var bytes = Convert.FromBase64String(b64);
                                using (var ms = new System.IO.MemoryStream(bytes))
                                {
                                    // Create a copy so the underlying stream can be disposed safely
                                    var img = Image.FromStream(ms);
                                    pb.Image = new System.Drawing.Bitmap(img);
                                }
                            }
                            else if (dto.Image.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                            {
                                // data URI like data:image/png;base64,...
                                var marker = "base64,";
                                var idx = dto.Image.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0)
                                {
                                    var b64 = dto.Image.Substring(idx + marker.Length);
                                    var bytes = Convert.FromBase64String(b64);
                                    using (var ms = new System.IO.MemoryStream(bytes))
                                    {
                                        var img = Image.FromStream(ms);
                                        pb.Image = new System.Drawing.Bitmap(img);
                                    }
                                }
                                else
                                {
                                    // fallback to using ImageLocation
                                    pb.ImageLocation = dto.Image;
                                }
                            }
                            else
                            {
                                // treat as file path or URL; prefer ImageLocation which loads asynchronously
                                if (System.IO.File.Exists(dto.Image) || Uri.IsWellFormedUriString(dto.Image, UriKind.Absolute))
                                {
                                    pb.ImageLocation = dto.Image;
                                }
                                else if (IsBase64String(dto.Image))
                                {
                                    // sometimes image stored as plain base64 (no prefix)
                                    var bytes = Convert.FromBase64String(dto.Image);
                                    using (var ms = new System.IO.MemoryStream(bytes))
                                    {
                                        var img = Image.FromStream(ms);
                                        pb.Image = new System.Drawing.Bitmap(img);
                                    }
                                }
                                else
                                {
                                    // unknown form -> clear image
                                    pb.Image = null;
                                }
                            }
                        }
                        else
                        {
                            pb.Image = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        // if any error, clear image and write debug info
                        Debug.WriteLine("ReturnBooks.dgvReturn_CellClick image load error: " + ex);
                        pb.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReturnBooks.dgvReturn_CellClick error: " + ex);
            }
        }

        // small helper to detect whether a string is base64
        private static bool IsBase64String(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return false;

            s = s.Trim();
            if (s.Length % 4 != 0)
                return false;

            try
            {
                Convert.FromBase64String(s);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Helper: safely get a string value from a row by column name or data property name
        private static string GetCellValue(DataGridViewRow row, string columnName)
        {
            try
            {
                var dgv = row.DataGridView;
                if (dgv == null)
                    return string.Empty;

                // try match by Column.Name or DataPropertyName (case-insensitive)
                var col = dgv.Columns.Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => string.Equals(c.Name, columnName, StringComparison.OrdinalIgnoreCase)
                                      || string.Equals(c.DataPropertyName, columnName, StringComparison.OrdinalIgnoreCase));

                if (col != null)
                {
                    var val = row.Cells[col.Index].Value;
                    return val?.ToString() ?? string.Empty;
                }

                // fallback: try find by header text
                col = dgv.Columns.Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => string.Equals(c.HeaderText, columnName, StringComparison.OrdinalIgnoreCase));
                if (col != null)
                {
                    var val = row.Cells[col.Index].Value;
                    return val?.ToString() ?? string.Empty;
                }
            }
            catch
            {
                // ignore and return empty
            }

            return string.Empty;
        }

        private static int ParseIntSafe(string s)
        {
            int v;
            return int.TryParse(s, out v) ? v : 0;
        }

        // Recursively find a child control by name
        private static Control FindControlRecursive(Control parent, string name)
        {
            if (parent == null || string.IsNullOrEmpty(name))
                return null;

            if (string.Equals(parent.Name, name, StringComparison.OrdinalIgnoreCase))
                return parent;

            foreach (Control child in parent.Controls)
            {
                var found = FindControlRecursive(child, name);
                if (found != null)
                    return found;
            }

            return null;
        }

        // Set the Text property on a found control (Label/TextBox/etc.) if it exists
        private void SetControlTextIfExists(string controlName, string text)
        {
            var ctl = FindControlRecursive(this, controlName);
            if (ctl != null)
            {
                try
                {
                    // Control.Text is available on Control base class
                    ctl.Text = text ?? string.Empty;
                }
                catch
                {
                    // ignore any control-specific errors
                }
            }
        }

        // New helper: try multiple control names
        private void SetControlTextIfAny(string[] controlNames, string text)
        {
            if (controlNames == null) return;
            foreach (var name in controlNames)
            {
                SetControlTextIfExists(name, text);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear selected model
                _selectedIssue = null;

                // Clear grid selection safely
                if (dgvReturn != null)
                {
                    try { dgvReturn.ClearSelection(); } catch { }
                    try
                    {
                        // Setting CurrentCell to null can throw for some grid states; guard it.
                        dgvReturn.CurrentCell = null;
                    }
                    catch { }
                }

                // Disable return button if present
                try { btnReturn.Enabled = false; } catch { }

                // Clear common UI text fields (try both naming conventions)
                var fields = new[]
                {
                    new[] { "txtIssueId", "txtIssue_id" },
                    new[] { "txtName", "txtIssue_name" },
                    new[] { "txtContact", "txtIssue_contact" },
                    new[] { "txtEmail", "txtIssue_email" },
                    new[] { "txtBookTitle", "txtBook_title" },
                    new[] { "txtAuthor" },
                    new[] { "txtDateIssue" },
                    new[] { "txtDateReturn" },
                    new[] { "txtStatus" }
                };

                foreach (var group in fields)
                    SetControlTextIfAny(group, string.Empty);

                // Clear picture box if present (handle both common names)
                var pb = FindControlRecursive(this, "pbImage") as PictureBox
                         ?? FindControlRecursive(this, "pictureBoxImage") as PictureBox
                         ?? FindControlRecursive(this, "picBoxIssued") as PictureBox;
                if (pb != null)
                {
                    try
                    {
                        pb.Image = null;
                        pb.ImageLocation = null;
                    }
                    catch { }
                }

                // Clear dtpIssue if exists
                try
                {
                    var dp = FindControlRecursive(this, "dtpIssue") as DateTimePicker;
                    if (dp != null)
                        dp.Value = DateTime.Today;
                }
                catch { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ReturnBooks.btnClear_Click error: " + ex);
            }
        }
    }
}
