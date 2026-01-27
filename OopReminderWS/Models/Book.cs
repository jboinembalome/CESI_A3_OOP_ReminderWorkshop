namespace OopReminderWS.Models;

internal sealed class Book(
    string title, 
    string author)
{
    public string Title { get; } = title;
    public string Author { get; } = author;
    public bool IsAvailable { get; set; } = true;
    public string BorrowerName { get; set; } = string.Empty;
    public DateTime? BorrowingDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public override string ToString() 
        => $"{Title} from {Author} - {(IsAvailable ? "Available" : $"Borrowed by {BorrowerName} until {ReturnDate!.Value.ToShortDateString()}")}";
}