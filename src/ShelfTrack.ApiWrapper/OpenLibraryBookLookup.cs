using System.Net.Http.Json;
using ShelfTrack.Application;
using ShelfTrack.Application.Interfaces;

namespace ShelfTrack.ApiWrapper;

public class OpenLibraryBookLookup(HttpClient httpClient) : IBookLookup
{
    public async Task<List<BookSuggestion>> SearchAsync(string query)
    {
        var url = $"https://openlibrary.org/search.json?q={Uri.EscapeDataString(query)}&fields=title,author_name,number_of_pages_median,cover_i&limit=10";

        var response = await httpClient.GetFromJsonAsync<OpenLibraryResponse>(url);

        if (response == null)
        {
            return new List<BookSuggestion>();
        }

        return response.Docs.Select(doc => new BookSuggestion(
            doc.Title,
            doc.AuthorName?.FirstOrDefault() ?? "",
            doc.NumberOfPages,
            doc.CoverId.HasValue ? $"https://covers.openlibrary.org/b/id/{doc.CoverId.Value}-M.jpg" : null
        )).ToList();
    }
}