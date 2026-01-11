using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace LibraryManagementSystem
{
    internal class DataIssueBooks
    {
        // Consider moving connection string to configuration later.
        private readonly string _connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30;";

        public int ID { get; set; }
        public string IssueID { get; set; }
        public string Name { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public string Image { get; set; }
        public string DateIssue { get; set; }
        public string DateReturn { get; set; }
        public string Status { get; set; }

        public List<DataIssueBooks> ReturnIssueBooksData()
        {
            var listData = new List<DataIssueBooks>();

            try
            {
                using (var connect = new SqlConnection(_connectionString))
                {
                    connect.Open();

                    // Determine which "delete" column exists in the issues table (defensive against schema inconsistencies).
                    string deleteColumn = null;
                    using (var colCmd = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS " +
                        "WHERE TABLE_NAME = 'issues' AND COLUMN_NAME IN ('date_delete','data_delete')", connect))
                    using (var colReader = colCmd.ExecuteReader())
                    {
                        if (colReader.Read())
                            deleteColumn = colReader.GetString(0);
                    }

                    // NOTE: column names for issue/return must match the schema. The UI/insert uses 'issue_date' and 'return_date'.
                    string selectData =
                        "SELECT id, issue_id, name, contact_no, email, book_title, author, image, issue_date, return_date, status " +
                        "FROM issues";

                    if (!string.IsNullOrEmpty(deleteColumn))
                    {
                        selectData += " WHERE " + deleteColumn + " IS NULL";
                    }

                    using (var cmd = new SqlCommand(selectData, connect))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var dib = new DataIssueBooks
                            {
                                ID = GetInt(reader, "id"),
                                IssueID = GetString(reader, "issue_id"),
                                Name = GetString(reader, "name"),
                                Contact = GetString(reader, "contact_no"),
                                Email = GetString(reader, "email"),
                                BookTitle = GetString(reader, "book_title"),
                                Author = GetString(reader, "author"),
                                Image = GetString(reader, "image"),
                                DateIssue = GetDateString(reader, "issue_date"),
                                DateReturn = GetDateString(reader, "return_date"),
                                Status = GetString(reader, "status")
                            };

                            listData.Add(dib);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Non-UI class: write to debug output so callers can inspect logs without showing UI dialogs here.
                Debug.WriteLine("DataIssueBooks.ReturnIssueBooksData error: " + ex);
            }

            return listData;
        }

        private static string GetString(IDataRecord reader, string columnName)
        {
            try
            {
                var ordinal = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(ordinal))
                    return string.Empty;

                var val = reader.GetValue(ordinal);
                // Use ToString for maximum compatibility (handles varchar/nvarchar and numeric->string)
                return val?.ToString() ?? string.Empty;
            }
            catch (IndexOutOfRangeException)
            {
                // Column missing -> return empty string
                return string.Empty;
            }
        }

        private static int GetInt(IDataRecord reader, string columnName)
        {
            try
            {
                var ordinal = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(ordinal))
                    return 0;

                var val = reader.GetValue(ordinal);
                // Convert.ToInt32 covers common numeric types; catch overflow/invalid conversions and return 0
                try
                {
                    return Convert.ToInt32(val);
                }
                catch
                {
                    return 0;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return 0;
            }
        }

        private static string GetDateString(IDataRecord reader, string columnName)
        {
            try
            {
                var ordinal = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(ordinal))
                    return string.Empty;

                var val = reader.GetValue(ordinal);
                if (val is DateTime dt)
                    return dt.ToString("yyyy-MM-dd"); // consistent, sortable format

                // fallback: attempt parse from string representation
                var s = val?.ToString();
                if (string.IsNullOrWhiteSpace(s))
                    return string.Empty;

                if (DateTime.TryParse(s, out var parsed))
                    return parsed.ToString("yyyy-MM-dd");

                return s;
            }
            catch (IndexOutOfRangeException)
            {
                return string.Empty;
            }
        }
    }
}
