using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;


namespace Voicila_Cristian_Lab2.Pages.Books;

public class EditModel(Voicila_Cristian_Lab2Context context) : BookFormPageModel(context)
{
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await Context.Book.Include(book => book.BookCategories)
            .SingleOrDefaultAsync(book => book.ID == id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        SelectedCategories = item.BookCategories.Select(link => link.CategoryID).ToArray();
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

        var item = await Context.Book.Include(book => book.BookCategories)
            .SingleOrDefaultAsync(book => book.ID == id);
        if (item is null)
        {
            return NotFound();
        }

        item.Title = Item.Title;
        item.Price = Item.Price;
        item.PublishingDate = Item.PublishingDate;
        item.AuthorID = Item.AuthorID;
        item.PublisherID = Item.PublisherID;
        UpdateBookCategories(item);
        await Context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
