using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceRazor.Data;
using EcommerceRazor.Models;

namespace EcommerceRazor.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;


    private readonly AppDbContext _context;
    public IList<Product> Products { get; set; } = new List<Product>();

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Products = _context.Products.ToList();
    }
}
