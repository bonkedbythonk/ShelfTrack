using ShelfTrack.Application;
using ShelfTrack.Application.Interfaces;

namespace ShelfTrack.Tests.Fakes;

public class FakeBookLookup : IBookLookup
{
    public List<BookSuggestion> Suggestions { get; } = new();
    public string? LastQuery { get; private set; }
    public int CallCount { get; private set; }
    
    public Task<List<BookSuggestion>> SearchAsync(string query)
    {
        LastQuery = query;
        CallCount++;
        return Task.FromResult(Suggestions);
    }
}