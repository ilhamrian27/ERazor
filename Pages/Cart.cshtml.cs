using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using EcommerceRazor.Data;
using EcommerceRazor.Models;
using EcommerceRazor.Helpers;

namespace EcommerceRazor.Pages;

public class CartModel : PageModel
{
    private readonly AppDbContext _context;
    public List<CartItem> Cart { get; set; } = new();

    public CartModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();
    }

    public IActionResult OnGetAdd(int id)
    {
        var product = _context.Products.Find(id);
        if (product == null) return RedirectToPage("/Index");

        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

        var item = cart.FirstOrDefault(c => c.ProductId == id);
        if (item != null)
        {
            item.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = 1
            });
        }

        HttpContext.Session.SetObject("Cart", cart);
        return RedirectToPage();
    }

    public IActionResult OnGetRemove(int id)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();
        cart.RemoveAll(c => c.ProductId == id);
        HttpContext.Session.SetObject("Cart", cart);
        return RedirectToPage();
    }
}
