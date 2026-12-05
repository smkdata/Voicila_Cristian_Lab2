using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Books;

public class IndexModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public IList<Book> Items { get; private set; } = new List<Book>();
    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }
    public SelectList AuthorOptions { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        AuthorOptions = new SelectList(await context.Authors.AsNoTracking()
            .OrderBy(author => author.LastName).ThenBy(author => author.FirstName).ToListAsync(),
            "ID", "FullName");
        var query = context.Book.AsNoTracking().Include(item => item.Author).Include(item => item.Publisher)
            .Include(item => item.BookCategories).ThenInclude(link => link.Category)
            .AsQueryable();
        if (AuthorID.HasValue)
        {
            query = query.Where(item => item.AuthorID == AuthorID);
        }

        Items = await query.OrderBy(item => item.Title).ThenBy(item => item.ID).ToListAsync();
    }
}
