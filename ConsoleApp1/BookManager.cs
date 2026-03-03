using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class BookManager
    {
        const string connectionString = "Server=localhost;Database=lms_db;User ID=root;Password=DefinedCodes;";

        int count = 0;
        public void AddBook()
        {
            using MySqlConnection connection = new MySqlConnection(connectionString);
           
            //Console.WriteLine("Connected to MySQL successfully.");
            //connection.Close();

            Console.Write("Enter Book title: ");
            string title = Console.ReadLine()!;

            Console.Write("Enter Book author: ");
            string author = Console.ReadLine()!;
            
            Console.Write("Enter Year of Publication: ");
            int yearOfPublication = int.Parse(Console.ReadLine()!);

            AvailabilityStatus status = AvailabilityStatus.Available;

            string insertQuery = "INSERT INTO books (author, title, availabilityStatus, yearOfPublication) VALUES (@author, @title, @availabilityStatus, @yearOfPublication)";
            using MySqlCommand cmd = new MySqlCommand(insertQuery, connection);

            cmd.Parameters.AddWithValue("@author", author);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@availabilityStatus", status);
            cmd.Parameters.AddWithValue("@yearOfPublication", yearOfPublication);

            connection.Open();
            cmd.ExecuteNonQuery();
            connection.Close();
            count++;
            Console.WriteLine($"{count} book(s) added successfully!");
        }

        public void ViewAllBooks()
        {
            using MySqlConnection connection = new MySqlConnection(connectionString);
            string selectQuery = "SELECT * FROM books";
            using MySqlCommand cmd = new MySqlCommand(selectQuery, connection);

            connection.Open();
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["id"]}, Author: {reader["author"]}, Title: {reader["title"]}, AvailabilityStatus: {reader["availabilityStatus"]}, YearOfPublication: {reader["yearOfPublication"]}");
            }
            connection.Close();


        }

        public void BorrowBook()
        {
            //Console.Write("Enter Book ID to borrow: ");
            //int bookId = int.Parse(Console.ReadLine()!);

            ////while(!Guid.TryParse(Console.ReadLine(), out bookId))
            ////{
            ////    Console.Write("Invalid id");
            ////}

            //var book = books.Where(b => b.Id == bookId).SingleOrDefault();
            //if (book is null) Console.WriteLine("Invalid book Id");
            //else if(book?.AvailabilityStatus == AvailabilityStatus.Borrowed) Console.WriteLine("Book not available");
            //else
            //{
            //    book?.AvailabilityStatus = AvailabilityStatus.Borrowed;

            //    Console.WriteLine($"Book with Title '{book?.Title}' borrowed successfully");
            //}
        }

        public void ReturnBook()
        {
            //Console.Write("Enter Book ID to return: ");
            //int bookId = int.Parse(Console.ReadLine()!);

            //var book = books.Where(b => b.Id == bookId).SingleOrDefault();
            //if (book is null) Console.WriteLine("Invalid book Id");
            //else
            //{
            //    book?.AvailabilityStatus = AvailabilityStatus.Available;

            //    Console.WriteLine($"Book with Title '{book?.Title}' returned successfully");
            //}
        }
    }
}
