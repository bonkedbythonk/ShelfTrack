using Microsoft.EntityFrameworkCore;
using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Persistence.Repositories;

public class ShelfRepository(ShelfTrackDbContext context) : IShelfRepository
{
    public async Task AddAsync(Shelf shelf)
    {
        context.Shelves.Add(shelf);
        await context.SaveChangesAsync();
    }

    public async Task<List<Shelf>> GetByReaderAsync(int readerId)
    {
        return await context.Shelves
            .Include(s => s.Books)
                .ThenInclude(b => b.ReadingProgress)
            .Where(s => s.ReaderId == readerId)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
    
    public async Task<Shelf?> GetByIdAsync(int readerId, int shelfId)
    {
        return await context.Shelves
            .Include(s => s.Books)
                .ThenInclude(b => b.ReadingProgress)
            .FirstOrDefaultAsync(s => s.Id == shelfId && s.ReaderId == readerId);
    }
    
    public async Task UpdateAsync(Shelf shelf)
    {
        await context.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(Shelf shelf)
    {
        context.Shelves.Remove(shelf);
        await context.SaveChangesAsync();
    }
}