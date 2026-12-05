using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Categories;

public class CreateModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public Category Item { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Item.ID = 0;
        context.Category.Add(Item);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
