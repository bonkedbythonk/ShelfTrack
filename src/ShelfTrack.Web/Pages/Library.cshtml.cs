using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShelfTrack.Application.Services;
using ShelfTrack.Domain;

namespace ShelfTrack.Web.Pages;

[Authorize]
public class LibraryModel(BookService bookService, ShelfService shelfService) : PageModel
{
    public List<Book> Books { get; set; } = new();
    public List<Shelf> Shelves { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task OnGetAsync()
    {
        Books = await bookService.GetLibraryAsync(AccountId);
        Shelves = await shelfService.GetShelvesByAccountAsync(AccountId);
    }

    public async Task<IActionResult> OnPostUpdatePageAsync(int bookId, int page)
    {
        try
        {
            bool isUpdated = await bookService.UpdatePageAsync(AccountId, bookId, page);
            if (!isUpdated)
            {
                Message = "Dit boek is niet gevonden.";
            }
        }
        catch (ArgumentException ex)
        {
            Message = ex.Message;
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCompleteAsync(int bookId)
    {
        await bookService.MarkAsCompletedAsync(AccountId, bookId);
        return RedirectToPage();
    }

    public ReadingProgress? ProgressOf(Book book)
    {
        return book.ReadingProgress.OrderByDescending(p => p.Id).FirstOrDefault();
    }
    
    public async Task<IActionResult> OnPostDeleteAsync(int bookId)
    {
        var deleted = await bookService.DeleteAsync(AccountId, bookId);
        if (!deleted)
        {
            Message = "Dit boek is niet gevonden.";
        }

        return RedirectToPage();
    }
    
    public async Task<IActionResult> OnPostAddToShelfAsync(int shelfId, int bookId)
    {
        bool success = await shelfService.AddBookToShelfAsync(AccountId, shelfId, bookId);
        if (!success)
        {
            Message = "Dit boek staat al op de plank of de plank is niet gevonden.";
        }
        return RedirectToPage();
    }
}