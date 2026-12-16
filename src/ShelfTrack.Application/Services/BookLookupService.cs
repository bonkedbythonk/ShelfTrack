using ShelfTrack.Application.Interfaces;
namespace ShelfTrack.Application.Services;

public class BookLookupService
{
    private readonly IBookLookup _bookLookup;

    public BookLookupService(IBookLookup bookLookup)
    {
        _bookLookup = bookLookup;
    }

    public async Task<List<BookSuggestion>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<BookSuggestion>();
        }
        
        query = query.Trim();
        
        if (query.Length < 3)
        {
            return new List<BookSuggestion>();
        }

        return await _bookLookup.SearchAsync(query);
    }
}