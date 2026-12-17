using ShelfTrack.Domain;

namespace ShelfTrack.Application.Interfaces;

public interface IShelfRepository
{
    Task AddAsync(Shelf shelf);
    Task<List<Shelf>> GetByAccountAsync(int accountId);
    Task<Shelf?> GetByIdAsync(int accountId, int shelfId);
    Task UpdateAsync(Shelf shelf);
    Task DeleteAsync(Shelf shelf);
}