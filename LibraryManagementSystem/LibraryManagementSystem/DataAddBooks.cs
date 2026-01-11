using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace LibraryManagementSystem
{
    internal class DataAddBooks
    {
        private SqlConnection connect = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\LibrarySystem.mdf;Integrated Security=True;Connect Timeout=30;");

        public int ID { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public string Published { get; set; }
        public string image { get; set; }
        public string Status { get; set; }

        public List<DataAddBooks> addBooksData()
        {
            var listData = new List<DataAddBooks>();

            try
            {
                if (connect.State != ConnectionState.Open)
                    connect.Open();

                // Use the correct column name: date_delete (not data_delete)
                const string selectData = "SELECT id, book_title, author, published_date, image, status FROM books WHERE date_delete IS NULL";

                using (var cmd = new SqlCommand(selectData, connect))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var dab = new DataAddBooks();

                        if (ColumnExists(reader, "id") && !reader.IsDBNull(reader.GetOrdinal("id")))
                            dab.ID = Convert.ToInt32(reader["id"]);

                        if (ColumnExists(reader, "book_title") && !reader.IsDBNull(reader.GetOrdinal("book_title")))
                            dab.BookTitle = reader["book_title"].ToString();
                        else
                            dab.BookTitle = string.Empty;

                        if (ColumnExists(reader, "author") && !reader.IsDBNull(reader.GetOrdinal("author")))
                            dab.Author = reader["author"].ToString();
                        else
                            dab.Author = string.Empty;

                        if (ColumnExists(reader, "published_date") && !reader.IsDBNull(reader.GetOrdinal("published_date")))
                            dab.Published = reader["published_date"].ToString();
                        else
                            dab.Published = string.Empty;

                        // Correctly assign the image column to the image property (was incorrectly writing to Published)
                        if (ColumnExists(reader, "image") && !reader.IsDBNull(reader.GetOrdinal("image")))
                            dab.image = reader["image"].ToString();
                        else
                            dab.image = string.Empty;

                        if (ColumnExists(reader, "status") && !reader.IsDBNull(reader.GetOrdinal("status")))
                            dab.Status = reader["status"].ToString();
                        else
                            dab.Status = string.Empty;

                        listData.Add(dab);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error loading books: " + ex.Message);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }

            return listData;
        }

        private bool ColumnExists(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
