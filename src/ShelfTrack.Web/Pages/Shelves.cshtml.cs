using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShelfTrack.Application.Services;
using ShelfTrack.Domain;

namespace ShelfTrack.Web.Pages;

[Authorize]
public class ShelvesModel(ShelfService shelfService) : PageModel
{
    public List<Shelf> Shelves { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    private int AccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task OnGetAsync()
    {
        Shelves = await shelfService.GetShelvesByAccountAsync(AccountId);
    }
    
    public async Task<IActionResult> OnPostCreateAsync(string name)
    {
        bool success = await shelfService.CreateShelfAsync(AccountId, name);
        if (!success)
        {
            Message = "Deze naam is leeg of bestaat al.";
        }

        return RedirectToPage();
    }
    
    public async Task<IActionResult> OnPostDeleteAsync(int shelfId)
    {
        bool success = await shelfService.DeleteShelfAsync(AccountId, shelfId);
        if (!success)
        {
            Message = "Deze plank is niet gevonden.";
        }
        return RedirectToPage();
    }
    
    public async Task<IActionResult> OnPostRemoveBookAsync(int shelfId, int bookId)
    {
        bool success = await shelfService.RemoveBookFromShelfAsync(AccountId, shelfId, bookId);
        if (!success)
        {
            Message = "Dit boek staat niet op de plank.";
        }
        return RedirectToPage();
    }
}