namespace LibraryManagementSystem.Features.Data.Models;

public class Book
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public int Quantity { get; set; } = 1;
    public bool IsAvailable => Quantity > 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
