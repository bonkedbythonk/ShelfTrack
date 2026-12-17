using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Application.Services;

public class ShelfService(IShelfRepository shelfRepository, IBookRepository bookRepository)
{
    public async Task<bool> CreateShelfAsync(int accountId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        string cleanName = name.Trim();

        var shelves = await shelfRepository.GetByAccountAsync(accountId);
        if (shelves.Any(s => string.Equals(s.Name, cleanName, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        var shelf = new Shelf
        {
            AccountId = accountId,
            Name = cleanName
        };

        await shelfRepository.AddAsync(shelf);
        return true;
    }
    
    public async Task<List<Shelf>> GetShelvesByAccountAsync(int accountId)
    {
        return await shelfRepository.GetByAccountAsync(accountId);
    }
    
    public async Task<bool> AddBookToShelfAsync(int accountId, int shelfId, int bookId)
    {
        var shelf = await shelfRepository.GetByIdAsync(accountId, shelfId);
        if (shelf == null)
        {
            return false;
        }

        var book = await bookRepository.GetByIdAsync(accountId, bookId);
        if (book == null)
        {
            return false;
        }

        if (shelf.Books.Any(b => b.Id == bookId))
        {
            return false;
        }

        shelf.Books.Add(book);
        await shelfRepository.UpdateAsync(shelf);
        return true;
    }
    
    public async Task<bool> RemoveBookFromShelfAsync(int accountId, int shelfId, int bookId)
    {
        var shelf = await shelfRepository.GetByIdAsync(accountId, shelfId);
        if (shelf == null)
        {
            return false;
        }

        var book = shelf.Books.FirstOrDefault(b => b.Id == bookId);
        if (book == null)
        {
            return false;
        }

        shelf.Books.Remove(book);
        await shelfRepository.UpdateAsync(shelf);
        return true;
    }
    
    public async Task<bool> DeleteShelfAsync(int accountId, int shelfId)
    {
        var shelf = await shelfRepository.GetByIdAsync(accountId, shelfId);
        if (shelf == null)
        {
            return false;
        }

        await shelfRepository.DeleteAsync(shelf);
        return true;
    }
}