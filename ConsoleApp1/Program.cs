using ConsoleApp1;

bool run = true;

BookManager _bookManager = new BookManager();

Console.WriteLine("Welcome to Library MAnagement System");
while(run)
{
    Console.WriteLine("Choose option below\n1. Add a book\n2. View All Books\n3. Borrow a book\n4. Return a Book\n5. Exit");
    int choice;

    while (!(int.TryParse(Console.ReadLine(), out choice) || choice >= 1 || choice <= 5))
    {
        Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
    }

    switch (choice)
    {
        case 1:
            _bookManager.AddBook();
            break;
        case 2: 
            _bookManager.ViewAllBooks();
            break;
        case 3:
            _bookManager.BorrowBook();
            break;
        case 4:
            _bookManager.ReturnBook();
            break;
        case 5:
            run = false;
            Console.WriteLine("Exiting the application. Goodbye!");
            break;
    }

}
