using ShelfTrack.Domain;

namespace ShelfTrack.Application.Interfaces;

public interface IBookRepository
{
    Task AddAsync(Book book);
    Task<List<Book>> GetByAccountAsync(int accountId);
    Task<Book?> GetByIdAsync(int accountId, int bookId);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Book book);
}