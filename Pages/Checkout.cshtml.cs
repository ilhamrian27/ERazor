using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CheckoutModel : PageModel
{
    private readonly TripayService _tripay;

    public CheckoutModel(TripayService tripay)
    {
        _tripay = tripay;
    }

    [BindProperty] public string CustomerName { get; set; }
    [BindProperty] public string CustomerEmail { get; set; }
    [BindProperty] public string CustomerPhone { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        string merchantRef = Guid.NewGuid().ToString();
        decimal amount = 100000; // total belanja (contoh)

        var result = await _tripay.CreateTransaction(
            "BRIVA",
            merchantRef,
            amount,
            CustomerName,
            CustomerEmail,
            CustomerPhone
        );

        TempData["TripayResult"] = result;
        return RedirectToPage("Success");
    }
}
