using Microsoft.AspNetCore.Mvc;
using Voicila_Cristian_Lab2.Data;

namespace Voicila_Cristian_Lab2.Pages.Books;

public class CreateModel(Voicila_Cristian_Lab2Context context) : BookFormPageModel(context)
{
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
        UpdateBookCategories(Item);
        Context.Book.Add(Item);
        await Context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
