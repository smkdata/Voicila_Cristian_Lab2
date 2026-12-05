using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Categories;

public class EditModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public Category Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Category.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Item.ID = id;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var item = await context.Category.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.CategoryName = Item.CategoryName;
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
