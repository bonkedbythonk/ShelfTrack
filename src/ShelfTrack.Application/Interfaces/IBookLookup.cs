namespace ShelfTrack.Application.Interfaces;

public interface IBookLookup
{
    Task<List<BookSuggestion>> SearchAsync(string query);
}