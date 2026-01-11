// See https://aka.ms/new-console-template for more information

using OopReminderWS.Models;

var library = new Library();
var exit = false;

while (!exit)
{
    DisplayMenu();

    var choice = Console.ReadKey();
    Console.Clear();

    switch (choice.KeyChar)
    {
        case '1':
            AddBook(library);
            break;
        case '2':
            RemoveBook(library);
            break;
        case '3':
            SearchBook(library);
            break;
        case '4':
            BorrowBook(library);
            break;
        case '5':
            ReturnBook(library);
            break;
        case '6':
            library.DisplayBooks();
            break;
        case '7':
            exit = true;
            Console.WriteLine("Thank you for using the library manager.");
            break;
        default:
            Console.WriteLine("Invalid choice, please try again.");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
    Console.Clear();
}

return;

static void DisplayMenu()
{
    Console.WriteLine("===== Library Menu =====");
    Console.WriteLine("1. Add a book");
    Console.WriteLine("2. Remove a book");
    Console.WriteLine("3. Search for a book");
    Console.WriteLine("4. Borrow a book");
    Console.WriteLine("5. Return a book");
    Console.WriteLine("6. Display all books");
    Console.WriteLine("7. Exit");
    Console.WriteLine("=============================");
    Console.Write("Your choice: ");
}

static void AddBook(Library library)
{
    Console.Write("Enter the book title: ");
    var title = Console.ReadLine();
    
    Console.Write("Enter the book author: ");
    var author = Console.ReadLine();
    
    var newBook = new Book(title!, author!);
    library.AddBook(newBook);
}

static void RemoveBook(Library library)
{
    Console.Write("Enter the title of the book to remove: ");
    var title = Console.ReadLine();
    
    library.RemoveBook(title!);
}

static void SearchBook(Library library)
{
    Console.Write("Enter the title of the book to search: ");
    var title = Console.ReadLine();
    
    var book = library.SearchBook(title!);

    if (book is null)
    {
        Console.WriteLine($"The book '{title}' was not found.");
        return;
    }

    Console.WriteLine(book.ToString());
}

static void BorrowBook(Library library)
{
    Console.Write("Enter the title of the book to borrow: ");
    var title = Console.ReadLine();
    
    Console.Write("Enter your name: ");
    var borrowerName = Console.ReadLine();
    
    library.BorrowBook(title!, borrowerName!);
}

static void ReturnBook(Library library)
{
    Console.Write("Enter the title of the book to return: ");
    var title = Console.ReadLine();
    
    library.ReturnBook(title!);
}