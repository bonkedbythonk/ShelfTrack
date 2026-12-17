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
    
    public Task<List<Shelf>> GetByAccountAsync(int accountId)
    {
        return Task.FromResult(Shelves.Where(s => s.AccountId == accountId).ToList());
    }
    
    public Task<Shelf?> GetByIdAsync(int accountId, int shelfId)
    {
        return Task.FromResult(Shelves.FirstOrDefault(s => s.Id == shelfId && s.AccountId == accountId));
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