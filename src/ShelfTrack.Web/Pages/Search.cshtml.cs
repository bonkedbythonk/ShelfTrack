using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShelfTrack.Application;
using ShelfTrack.Application.Services;

namespace ShelfTrack.Web.Pages;

[Authorize]
public class SearchModel(BookLookupService bookLookupService, BookService bookService) : PageModel
{
    public string? Query { get; set; }
    public IReadOnlyList<BookSuggestion> Results { get; set; } = [];
    public bool Unavailable { get; set; }

    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task OnGetAsync(string? q)
    {
        Query = q;

        if (string.IsNullOrWhiteSpace(q))
        {
            return;
        }

        try
        {
            Results = await bookLookupService.SearchAsync(q ?? "");
        }
        catch (HttpRequestException)
        {
            Unavailable = true;
        }
    }

    public async Task<IActionResult> OnGetSuggestAsync(string? q)
    {
        try
        {
            var suggestions = await bookLookupService.SearchAsync(q ?? "");
            return new JsonResult(suggestions);
        }
        catch (HttpRequestException)
        {
            return new JsonResult(new List<BookSuggestion>());
        }
    }

    public async Task<IActionResult> OnPostAddAsync(string title, string author, int? pageCount, string? coverUrl)
    {
        await bookService.AddAsync(AccountId, title, author, pageCount, coverUrl, null);
        return RedirectToPage("/Library");
    }
}
