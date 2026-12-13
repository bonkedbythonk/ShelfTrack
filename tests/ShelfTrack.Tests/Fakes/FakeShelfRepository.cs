using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Tests.Fakes;

public class FakeShelfRepository : IShelfRepository
{
    public List<Shelf> Shelves { get; } = new();
    
    public Task AddAsync(Shelf shelf)
    {
        Shelves.Add(shelf);
        return Task.CompletedTask;
    }
    
    public Task<List<Shelf>> GetByReaderAsync(int readerId)
    {
        return Task.FromResult(Shelves.Where(s => s.ReaderId == readerId).ToList());
    }
    
    public Task<Shelf?> GetByIdAsync(int readerId, int shelfId)
    {
        return Task.FromResult(Shelves.FirstOrDefault(s => s.Id == shelfId && s.ReaderId == readerId));
    }
    
    public Task UpdateAsync(Shelf shelf)
    {
        return Task.CompletedTask;
    }
    
    public Task DeleteAsync(Shelf shelf)
    {
        Shelves.Remove(shelf);
        return Task.CompletedTask;
    }
}