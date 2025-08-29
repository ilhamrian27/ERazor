// Services/TripayService.cs
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

public class TripayService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey = "YOUR_TRIPAY_API_KEY";
    private readonly string _privateKey = "YOUR_TRIPAY_PRIVATE_KEY";
    private readonly string _merchantCode = "TXXXX";

    public TripayService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<string> CreateTransaction(string method, string merchantRef, decimal amount,
        string customerName, string customerEmail, string customerPhone)
    {
        string signatureRaw = _merchantCode + merchantRef + amount;
        string signature;
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_privateKey)))
        {
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signatureRaw));
            signature = BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        var payload = new Dictionary<string, object>
        {
            { "method", method },
            { "merchant_ref", merchantRef },
            { "amount", amount },
            { "customer_name", customerName },
            { "customer_email", customerEmail },
            { "customer_phone", customerPhone },
            { "signature", signature }
        };

        var response = await _httpClient.PostAsync(
            "https://tripay.co.id/api/transaction/create",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        );

        return await response.Content.ReadAsStringAsync();
    }
}
