using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Application.Services;

public class ShelfService(IShelfRepository shelfRepository)
{
    public async Task<bool> CreateShelfAsync(int readerId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        string cleanName = name.Trim();

        var shelves = await shelfRepository.GetByReaderAsync(readerId);
        if (shelves.Any(s => string.Equals(s.Name, cleanName, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        var shelf = new Shelf
        {
            ReaderId = readerId,
            Name = cleanName
        };

        await shelfRepository.AddAsync(shelf);
        return true;
    }
    
    public async Task<List<Shelf>> GetShelvesByReaderAsync(int readerId)
    {
        return await shelfRepository.GetByReaderAsync(readerId);
    }
    
}