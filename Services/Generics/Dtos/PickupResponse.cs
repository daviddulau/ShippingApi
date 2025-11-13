using System.Text.Json.Serialization;

namespace ShippingApi.Services.Generics.Dtos;

public record PickupResponse
{
	[JsonPropertyName("dispatchConfirmationNumbers")]
	public List<string>? DispatchConfirmationNumbers { get; init; }

	[JsonPropertyName("readyByTime")]
	public TimeOnly? ReadyByTime { get; init; }

	[JsonPropertyName("nextPickupDate")]
	public DateTime? NextPickupDate { get; init; }

	[JsonPropertyName("pickupDetails")]
	public PickupAddress? PickupDetails { get; init; }
}
