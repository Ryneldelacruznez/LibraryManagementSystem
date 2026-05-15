using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Services.Interfaces;
using LibraryManagementSystem.Features.Repositories.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;

        public BookService(IBookRepository bookRepository, IAuthorRepository authorRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
        }

        public async Task<List<Book>> GetBooksAsync()
        {
            var books = await _bookRepository.GetBooksWithAuthorsAsync();
            return books.ToList();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetBookWithAuthorByIdAsync(id);
        }

        public async Task<bool> AddBookAsync(Book book)
        {
            await _bookRepository.AddAsync(book);
            return await _bookRepository.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            _bookRepository.Update(book);
            return await _bookRepository.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return false;
            _bookRepository.Remove(book);
            return await _bookRepository.SaveChangesAsync() > 0;
        }

        public async Task<List<Author>> GetAuthorsAsync()
        {
            var authors = await _authorRepository.GetAllAsync();
            return authors.ToList();
        }

        public async Task<Author?> GetAuthorByNameAsync(string name)
        {
            var authors = await _authorRepository.FindAsync(a => a.Name == name);
            return authors.FirstOrDefault();
        }

        public async Task<bool> AddAuthorAsync(Author author)
        {
            await _authorRepository.AddAsync(author);
            return await _authorRepository.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAuthorAsync(Author author)
        {
            _authorRepository.Update(author);
            return await _authorRepository.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAuthorAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return false;
            _authorRepository.Remove(author);
            return await _authorRepository.SaveChangesAsync() > 0;
        }
    }
}
