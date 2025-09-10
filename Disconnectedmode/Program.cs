using System;
using Microsoft.Data.SqlClient;

namespace LibraryApp
{
    class Program
    {
        static string connectionString = @"(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;";

        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- Library Management ---");
                Console.WriteLine("1- Show All Books");
                Console.WriteLine("2- Insert Book");
                Console.WriteLine("3- Exit");
                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowBooks();
                        break;
                    case "2":
                        InsertBook();
                        break;
                    case "3":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static void ShowBooks()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Books";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\nID\tTitle\tAuthorId\tCategoryId\tYear\tPrice");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["BookId"]}\t{reader["Title"]}\t{reader["AuthorId"]}\t{reader["CategoryId"]}\t{reader["PublishedYear"]}\t{reader["Price"]}");
                }
                reader.Close();

                Console.Write("\nSelect BookId to Update/Delete (or press Enter to go back): ");
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) return;

                if (!int.TryParse(input, out int bookId))
                {
                    Console.WriteLine("Invalid BookId.");
                    return;
                }

                Console.Write("Do you want to Update(U) or Delete(D)? ");
                string action = Console.ReadLine().ToUpper();

                if (action == "U")
                    UpdateBook(bookId);
                else if (action == "D")
                    DeleteBook(bookId);
                else
                    Console.WriteLine("Invalid action.");
            }
        }

        static void UpdateBook(int bookId)
        {
            Console.WriteLine("Which column to update? (Title, PublishedYear, Price)");
            string column = Console.ReadLine();

            if (column != "Title" && column != "PublishedYear" && column != "Price")
            {
                Console.WriteLine("Invalid column or FK column cannot be updated.");
                return;
            }

            Console.Write("Enter new value: ");
            string newValue = Console.ReadLine();

            string query = $"UPDATE Books SET {column} = @value WHERE BookId = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);

                if (column == "PublishedYear")
                    cmd.Parameters.AddWithValue("@value", int.Parse(newValue));
                else if (column == "Price")
                    cmd.Parameters.AddWithValue("@value", decimal.Parse(newValue));
                else
                    cmd.Parameters.AddWithValue("@value", newValue);

                cmd.Parameters.AddWithValue("@id", bookId);
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"{rows} row(s) updated.");
            }
        }

        static void DeleteBook(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Books WHERE BookId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bookId);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"{rows} row(s) deleted.");
            }
        }

        static void InsertBook()
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter AuthorId: ");
            int authorId = int.Parse(Console.ReadLine());

            Console.Write("Enter CategoryId: ");
            int categoryId = int.Parse(Console.ReadLine());

            Console.Write("Enter PublishedYear: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Books (Title, AuthorId, CategoryId, PublishedYear, Price) VALUES (@title,@auth,@cat,@year,@price)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@auth", authorId);
                cmd.Parameters.AddWithValue("@cat", categoryId);
                cmd.Parameters.AddWithValue("@year", year);
                cmd.Parameters.AddWithValue("@price", price);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"{rows} row(s) inserted.");
            }
        }
    }
}
