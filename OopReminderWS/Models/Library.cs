namespace OopReminderWS.Models;

internal sealed class Library
{
    private readonly List<Book> _books = new();

    public void AddBook(Book book)
    {
        _books.Add(book);
        
        Console.WriteLine($"The book '{book.Title}' has been added to the {nameof(Library)}.");
    }

    public void RemoveBook(string bookTitle)
    {
        var book = SearchBook(bookTitle);

        if (book is null)
        {
            Console.WriteLine($"Book '{bookTitle}' not found.");
            return;
        }
        
        _books.Remove(book);
        
        Console.WriteLine($"The book '{bookTitle}' has been removed.");
    }

    public Book? SearchBook(string bookTitle) 
        => _books.FirstOrDefault(x => x.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));

    public void BorrowBook(string bookTitle, string borrowerName)
    {
        var book = SearchBook(bookTitle);

        if (book is null)
        {
            Console.WriteLine($"Book '{bookTitle}' not found.");
            return;
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine($"The book '{bookTitle}' has already been borrowed.");
            return;
        }

        book.IsAvailable = false;
        book.BorrowerName = borrowerName;
        book.BorrowingDate = DateTime.Now;
        book.ReturnDate = DateTime.Now.AddDays(14);
        
        Console.WriteLine($"The book '{bookTitle}' has been borrowed by {borrowerName}.");
    }

    public void ReturnBook(string bookTitle)
    {
        var book = SearchBook(bookTitle);
        
        if (book is null)
        {
            Console.WriteLine($"Book '{bookTitle}' not found.");
            return;
        }

        if (book.IsAvailable)
        {
            Console.WriteLine($"The book '{bookTitle}' was not borrowed.");
            return;
        }

        book.IsAvailable = true;
        book.BorrowerName = string.Empty;
        book.BorrowingDate = null;
        book.ReturnDate = null;
        
        Console.WriteLine($"The book '{bookTitle}' has been returned to the {nameof(Library)}.");
    }

    public void DisplayBooks()
    {
        if (_books.Count > 0)
        {
            Console.WriteLine($"Books in the {nameof(Library)}:");
            
            foreach (var book in _books)
            {
                Console.WriteLine(book.ToString());
            }
        }
        else
        {
            Console.WriteLine($"The {nameof(Library)} is empty.");
        }
    }
}