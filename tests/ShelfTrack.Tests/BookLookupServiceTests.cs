using ShelfTrack.Application;
using ShelfTrack.Application.Services;
using ShelfTrack.Tests.Fakes;

namespace ShelfTrack.Tests;

public class BookLookupServiceTests
{
    [Fact]
    public async Task SearchAsync_QueryTooShort_ReturnsEmptyAndDoesNotCallLookup()
    {
        var lookup = new FakeBookLookup();
        var service = new BookLookupService(lookup);

        var result = await service.SearchAsync("a");

        Assert.Empty(result);
        Assert.Equal(0, lookup.CallCount);
    }
    
    [Fact]
    public async Task SearchAsync_QueryWithSpaces_PassesTrimmedQueryToLookup()
    {
        var lookup = new FakeBookLookup();
        var service = new BookLookupService(lookup);

        await service.SearchAsync("  Harry Potter  ");

        Assert.Equal(1, lookup.CallCount);
        Assert.Equal("Harry Potter", lookup.LastQuery);
    }
    
    [Fact]
    public async Task SearchAsync_ValidQuery_ReturnsResultsFromLookup()
    {
        var lookup = new FakeBookLookup();
        lookup.Suggestions.Add(new BookSuggestion("Title1", "Author1", 100, null));
        lookup.Suggestions.Add(new BookSuggestion("Title2", "Author2", 200, null));
        var service = new BookLookupService(lookup);

        var result = await service.SearchAsync("Harry Potter");

        Assert.Equal(2, result.Count);
        Assert.Equal("Title1", result[0].Title);
        Assert.Equal("Author1", result[0].Author);
        Assert.Equal(100, result[0].PageCount);
    }
}