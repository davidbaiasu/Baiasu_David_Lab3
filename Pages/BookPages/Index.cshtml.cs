using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Baiasu_David_Lab3.Models;

namespace Baiasu_David_Lab3.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Baiasu_David_Lab3Context _context;

    public IndexModel(Baiasu_David_Lab3Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Book = await _context.Book
            .Include(b=>b.Publisher)
            .Include(b=>b.Author)
            .ToListAsync();
    }
}
