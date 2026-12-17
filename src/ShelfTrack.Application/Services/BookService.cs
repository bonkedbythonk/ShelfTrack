using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Application.Services;

public class BookService(IBookRepository bookRepository)
{
    public async Task<bool> AddAsync(int accountId, string title, string author, int? pageCount, string? coverImageUrl, string? description)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
        {
            return false;
        }

        var book = new Book
        {
            AccountId = accountId,
            Title = title.Trim(),
            Author = author.Trim(),
            PageCount = pageCount,
            CoverImageUrl = coverImageUrl,
            Description = description
        };
        
        book.ReadingProgress.Add(new ReadingProgress());
        await bookRepository.AddAsync(book);
        return true;
    }

    public async Task<List<Book>> GetLibraryAsync(int accountId)
    {
        return await bookRepository.GetByAccountAsync(accountId);
    }
    
    public async Task<bool> UpdatePageAsync(int accountId, int bookId, int page)
    {
        var book = await bookRepository.GetByIdAsync(accountId, bookId);
        if (book == null)
        {
            return false;
        }

        var progress = book.ReadingProgress.OrderByDescending(p => p.Id).First();
        progress.UpdatePage(page, book.PageCount);

        await bookRepository.UpdateAsync(book);
        return true;
    }

    public async Task<bool> MarkAsCompletedAsync(int accountId, int bookId)
    {
        var book = await bookRepository.GetByIdAsync(accountId, bookId);
        if (book == null)
        {
            return false;
        }

        var progress = book.ReadingProgress.OrderByDescending(p => p.Id).First();
        progress.MarkAsCompleted(book.PageCount);

        await bookRepository.UpdateAsync(book);
        return true;
    }
    
    public async Task<bool> DeleteAsync(int accountId, int bookId)
    {
        var book = await bookRepository.GetByIdAsync(accountId, bookId);
        if (book == null)
        {
            return false;
        }

        await bookRepository.DeleteAsync(book);
        return true;
    }
}