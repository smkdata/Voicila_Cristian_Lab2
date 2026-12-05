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

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? SortOrder { get; set; }

    public string TitleSort => string.IsNullOrEmpty(SortOrder) ? "title_desc" : "";
    public string AuthorSort => SortOrder == "author" ? "author_desc" : "author";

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

        var term = SearchString?.Trim();
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(book => book.Title.Contains(term) ||
                (book.Author != null &&
                 ((book.Author.FirstName ?? "") + " " + book.Author.LastName).Trim().Contains(term)));
        }

        System.Linq.Expressions.Expression<Func<Book, string>> authorName = book =>
            book.Author == null ? "" : ((book.Author.FirstName ?? "") + " " + book.Author.LastName).Trim();
        var ordered = SortOrder switch
        {
            "title_desc" => query.OrderByDescending(book => book.Title),
            "author" => query.OrderBy(authorName).ThenBy(book => book.Title),
            "author_desc" => query.OrderByDescending(authorName).ThenBy(book => book.Title),
            _ => query.OrderBy(book => book.Title)
        };
        Items = await ordered.ThenBy(book => book.ID).ToListAsync();
    }
}
