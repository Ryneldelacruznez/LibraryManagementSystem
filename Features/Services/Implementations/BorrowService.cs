using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Services.Interfaces;
using LibraryManagementSystem.Features.Repositories.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IBookRepository _bookRepository;

        public BorrowService(IBorrowRepository borrowRepository, IBookRepository bookRepository)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
        }

        public async Task<List<Borrow>> GetBorrowsAsync()
        {
            var borrows = await _borrowRepository.GetBorrowsWithDetailsAsync();
            return borrows.ToList();
        }

        public async Task<bool> CreateBorrowAsync(int bookId, int userId, int quantity)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null || book.Quantity < quantity || quantity <= 0) return false;

            var borrow = new Borrow
            {
                BookId = bookId,
                UserId = userId,
                Quantity = quantity,
                BorrowedAt = DateTime.UtcNow
            };

            book.Quantity -= quantity;
            _bookRepository.Update(book);
            await _borrowRepository.AddAsync(borrow);
            
            return await _borrowRepository.SaveChangesAsync() > 0;
        }

        public async Task<bool> ReturnBookAsync(int borrowId)
        {
            var borrow = await _borrowRepository.GetByIdAsync(borrowId);
            if (borrow == null) return false;
            
            // If already returned, just return true
            if (borrow.ReturnedAt != null) return true;

            // Set return date
            borrow.ReturnedAt = DateTime.UtcNow;
            
            // Update book quantity
            var book = await _bookRepository.GetByIdAsync(borrow.BookId);
            if (book != null)
            {
                book.Quantity += borrow.Quantity;
                _bookRepository.Update(book);
            }

            // Force update to ensure EF tracks the change
            _borrowRepository.Update(borrow);
            
            // Save changes
            await _borrowRepository.SaveChangesAsync();
            
            // Return true regardless of SaveChanges result because we've set the property
            // and called Update/Save. If it fails, it will throw.
            return true;
        }
    }
}
