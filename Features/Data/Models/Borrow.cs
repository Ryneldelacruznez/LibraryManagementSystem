namespace LibraryManagementSystem.Features.Data.Models;

public class Borrow
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int UserId { get; set; }              // FK to your existing User.Id
    public LibraryManagementSystem.Features.Data.Models.User? User { get; set; }
    public int Quantity { get; set; } = 1;
    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnedAt { get; set; }

    public bool IsReturned => ReturnedAt.HasValue;
}
