using Microsoft.Data.SqlClient;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using WpfBooksApp.Models;
using static System.Reflection.Metadata.BlobBuilder;


namespace WpfBooksApp.Services
{
    public class DatabaseService
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BOOKS;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";


        public ObservableCollection<Book> GetAllBooks()
        {
            ObservableCollection<Book> books =
                new ObservableCollection<Book>();

            string query = "SELECT * FROM Books";

            using (SqlConnection conn =
                   new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new Book
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Author = reader["Author"].ToString(),
                        Genre = reader["Genre"].ToString(),
                        Year = Convert.ToInt32(reader["Year"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        InStock = Convert.ToInt32(reader["InStock"])
                    });
                }
            }

            return books;
        }

        public void AddBook(Book book)
        {
            string query = @"
                INSERT INTO Books
                (Title, Author, Genre, Year, Price, InStock)

                VALUES
                (@Title, @Author, @Genre,
                 @Year, @Price, @InStock)";

            using (SqlConnection conn =
                   new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Genre", book.Genre);
                cmd.Parameters.AddWithValue("@Year", book.Year);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                cmd.Parameters.AddWithValue("@InStock", book.InStock);
                cmd.ExecuteNonQuery();

            }
        }

        public void UpdateBook(Book book)
        {
            string query = @"
                UPDATE Books
                SET
                    Title = @Title,
                    Author = @Author,
                    Genre = @Genre,
                    Year = @Year,
                    Price = @Price,
                    InStock = @InStock
                WHERE Id = @Id";

            using (SqlConnection conn =
                   new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", book.Id);
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Genre", book.Genre);
                cmd.Parameters.AddWithValue("@Year", book.Year);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                cmd.Parameters.AddWithValue("@InStock", book.InStock);

                int rowsAffected =
                    cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    throw new Exception(
                        "Книга не найдена!");
                }
            }
        }

        public void DeleteBook(int id)
        {
            string query =
                "DELETE FROM Books WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn =
                       new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}