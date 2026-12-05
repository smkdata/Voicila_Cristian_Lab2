using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Categories;

public class DetailsModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public Category Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Category.AsNoTracking()
            .SingleOrDefaultAsync(item => item.ID == id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        return Page();
    }
}
