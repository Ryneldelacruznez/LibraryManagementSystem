namespace LibraryManagementSystem.Features.Data.Models;

public class Author
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Book>? Books { get; set; }
}
