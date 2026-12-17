using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Tests.Fakes;

public class FakeBookRepository : IBookRepository
{
    public List<Book> Books { get; } = new();

    public Task AddAsync(Book book)
    {
        Books.Add(book);
        return Task.CompletedTask;
    }

    public Task<List<Book>> GetByAccountAsync(int accountId)
    {
        return Task.FromResult(Books.Where(b => b.AccountId == accountId).ToList());
    }
    
    public Task<Book?> GetByIdAsync(int accountId, int bookId)
    {
        return Task.FromResult(Books.FirstOrDefault(b => b.Id == bookId && b.AccountId == accountId));
    }

    public Task UpdateAsync(Book book)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Book book)
    {
        Books.Remove(book);
        return Task.CompletedTask;
    }
}