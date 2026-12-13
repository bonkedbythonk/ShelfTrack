using ShelfTrack.Domain;

namespace ShelfTrack.Application.Interfaces;

public interface IShelfRepository
{
    Task AddAsync(Shelf shelf);
    Task<List<Shelf>> GetByReaderAsync(int readerId);
    Task<Shelf?> GetByIdAsync(int readerId, int shelfId);
    Task UpdateAsync(Shelf shelf);
    Task DeleteAsync(Shelf shelf);
}