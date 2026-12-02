using Microsoft.EntityFrameworkCore;
using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Persistence.Repositories;

public class BookRepository(ShelfTrackDbContext context) : IBookRepository
{
    public async Task AddAsync(Book book)
    {
        context.Books.Add(book);
        await context.SaveChangesAsync();
    }

    public async Task<List<Book>> GetByReaderAsync(int readerId)
    {
        return await context.Books
            .Include(b => b.ReadingProgress)
            .Where(b => b.ReaderId == readerId)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }
    
    public async Task<Book?> GetByIdAsync(int readerId, int bookId)
    {
        return await context.Books
            .Include(b => b.ReadingProgress)
            .FirstOrDefaultAsync(b => b.Id == bookId && b.ReaderId == readerId);
    }
    
    public async Task UpdateAsync(Book book)
    {
        await context.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(Book book)
    {
        context.Books.Remove(book);
        await context.SaveChangesAsync();
    }
}