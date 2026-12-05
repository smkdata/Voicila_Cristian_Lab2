using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Publishers;

public class CreateModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public Publisher Item { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Item.ID = 0;
        Item.Books.Clear();
        context.Publisher.Add(Item);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
