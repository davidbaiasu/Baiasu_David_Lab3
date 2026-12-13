using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Baiasu_David_Lab3.Models;

namespace Baiasu_David_Lab3.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Baiasu_David_Lab3Context _context;

    public IndexModel(Baiasu_David_Lab3Context context)
    {
        _context = context;
    }

    public IList<Publisher> Publisher { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Publisher = await _context.Publisher.ToListAsync();
    }
}
