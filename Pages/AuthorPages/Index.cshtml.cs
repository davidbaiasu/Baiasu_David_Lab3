using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Baiasu_David_Lab3.Models;

namespace Baiasu_David_Lab3.Pages.AuthorPages;

public class IndexModel : PageModel
{
    private readonly Baiasu_David_Lab3Context _context;

    public IndexModel(Baiasu_David_Lab3Context context)
    {
        _context = context;
    }

    public IList<Author> Author { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Author = await _context.Author.ToListAsync();
    }
}
