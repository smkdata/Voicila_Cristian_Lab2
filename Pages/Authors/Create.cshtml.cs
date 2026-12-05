using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voicila_Cristian_Lab2.Data;
using AuthorEntity = Voicila_Cristian_Lab2.Models.Authors;

namespace Voicila_Cristian_Lab2.Pages.Authors;

public class CreateModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public AuthorEntity Item { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Item.ID = 0;
        Item.Books.Clear();
        context.Authors.Add(Item);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}