using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;


namespace Voicila_Cristian_Lab2.Pages.Categories;

public class IndexModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public IList<Category> Items { get; private set; } = new List<Category>();
    public async Task OnGetAsync()
    {
        Items = await context.Category.AsNoTracking().OrderBy(item => item.CategoryName)
            .ThenBy(item => item.ID).ToListAsync();
    }
}
