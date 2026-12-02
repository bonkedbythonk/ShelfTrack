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

    public Task<List<Book>> GetByReaderAsync(int readerId)
    {
        return Task.FromResult(Books.Where(b => b.ReaderId == readerId).ToList());
    }
    
    public Task<Book?> GetByIdAsync(int readerId, int bookId)
    {
        return Task.FromResult(Books.FirstOrDefault(b => b.Id == bookId && b.ReaderId == readerId));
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