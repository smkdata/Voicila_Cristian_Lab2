using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;


namespace Voicila_Cristian_Lab2.Pages.Books;

public class EditModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public Book Item { get; set; } = new();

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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Book.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        await LoadOptionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Item.ID = id;
        await ValidateRelationshipsAsync();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        var item = await context.Book.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.Title = Item.Title;
        item.Price = Item.Price;
        item.PublishingDate = Item.PublishingDate;
        item.AuthorID = Item.AuthorID;
        item.PublisherID = Item.PublisherID;
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
