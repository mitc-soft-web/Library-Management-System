using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class BookManager
    {
        List<Book> books = new List<Book>();
        int count = 0;
        public void AddBook()
        {
            Console.Write("Enter Book title: ");
            string title = Console.ReadLine()!;

            Console.Write("Enter Book author: ");
            string author = Console.ReadLine()!;
            
            Console.Write("Enter Year of Publication: ");
            int yearOfPublication = int.Parse(Console.ReadLine()!);

            AvailabilityStatus status = AvailabilityStatus.Available;

            Book book = new Book
            {
                Title = title,
                Author = author,
                YearOfPublication = yearOfPublication,
                AvailabilityStatus = status
            };

            books.Add(book);
            count++;
            Console.WriteLine($"{count} book(s) added successfully!");
        }

        public void ViewAllBooks()
        {
            if(books is null || !books.Any()) Console.WriteLine("No books found");

            foreach (var book in books!)
            {
                Console.WriteLine($"ID: {book.Id}, Title: {book.Title}, Author: {book.Author}, Year: {book.YearOfPublication}, Status: {book.AvailabilityStatus}");
            }
        }

        public void BorrowBook()
        {
            Console.Write("Enter Book ID to borrow: ");
            Guid bookId;

            while(!Guid.TryParse(Console.ReadLine(), out bookId))
            {
                Console.Write("Invalid id");
            }

            var book = books.Where(b => b.Id == bookId).SingleOrDefault();
            if (book is null) Console.WriteLine("Invalid book Id");
            else if(book?.AvailabilityStatus == AvailabilityStatus.Borrowed) Console.WriteLine("Book not available");
            else
            {
                book?.AvailabilityStatus = AvailabilityStatus.Borrowed;

                Console.WriteLine($"Book with Title '{book?.Title}' borrowed successfully");
            }
        }

        public void ReturnBook()
        {
            Console.Write("Enter Book ID to return: ");
            Guid bookId;

            while (!Guid.TryParse(Console.ReadLine(), out bookId))
            {
                Console.Write("Invalid id");
            }

            var book = books.Where(b => b.Id == bookId).SingleOrDefault();
            if (book is null) Console.WriteLine("Invalid book Id");
            else
            {
                book?.AvailabilityStatus = AvailabilityStatus.Available;

                Console.WriteLine($"Book with Title '{book?.Title}' returned successfully");
            }
        }
    }
}
