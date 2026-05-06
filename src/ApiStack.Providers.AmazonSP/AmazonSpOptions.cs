namespace ApiStack.Providers.AmazonSP;

public class AmazonSpOptions
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://sellingpartnerapi-na.amazon.com/";
}
