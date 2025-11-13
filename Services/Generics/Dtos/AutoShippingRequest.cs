using System.Text.Json.Serialization;

namespace ShippingApi.Services.Generics.Dtos;

public class AutoShippingRequest
{
	[JsonPropertyName("AwbNumber")]
	public string AwbNumber { get; set; } = string.Empty;
}
