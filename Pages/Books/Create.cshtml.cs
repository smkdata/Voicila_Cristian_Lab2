using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Books;

public class CreateModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public Book Item { get; set; } = new() { PublishingDate = DateTime.Today };

    public SelectList AuthorOptions { get; private set; } = null!;
    public SelectList PublisherOptions { get; private set; } = null!;

    private async Task LoadOptionsAsync()
    {
        AuthorOptions = new SelectList(await context.Authors.AsNoTracking()
            .OrderBy(author => author.LastName).ThenBy(author => author.FirstName).ToListAsync(),
            "ID", "FullName", Item.AuthorID);
        PublisherOptions = new SelectList(await context.Publisher.AsNoTracking()
            .OrderBy(publisher => publisher.PublisherName).ToListAsync(),
            "ID", "PublisherName", Item.PublisherID);
    }

    private async Task ValidateRelationshipsAsync()
    {
        if (Item.AuthorID.HasValue &&
            !await context.Authors.AnyAsync(author => author.ID == Item.AuthorID))
        {
            ModelState.AddModelError("Item.AuthorID", "Choose an existing author.");
        }

        if (Item.PublisherID.HasValue &&
            !await context.Publisher.AnyAsync(publisher => publisher.ID == Item.PublisherID))
        {
            ModelState.AddModelError("Item.PublisherID", "Choose an existing publisher.");
        }
    }

    public Task OnGetAsync() => LoadOptionsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await ValidateRelationshipsAsync();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        Item.ID = 0;
        Item.Author = null;
        Item.Publisher = null;
        context.Book.Add(Item);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
