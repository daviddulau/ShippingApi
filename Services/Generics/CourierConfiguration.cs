namespace ShippingApi.Services.Generics;

public class CourierConfiguration
{
    public required string BaseUrl { get; set; }
    public required string ApiKey { get; set; }
    public required string AccountNumber { get; set; }
}
