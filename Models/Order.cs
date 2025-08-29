namespace EcommerceRazor.Models;

public class Order {
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string TripayReference { get; set; } = "";
    public string Status { get; set; } = "UNPAID";
}
