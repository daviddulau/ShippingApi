using System.Text.Json.Serialization;

namespace ShippingApi.Services.Generics.Dtos;

public record PickupRequest
{
	[JsonPropertyName("plannedPickupDateAndTime")]
	public DateTime PlannedPickupDateAndTime { get; init; }

	[JsonPropertyName("closeTime")]
	public DateTime CloseTime { get; init; }

	[JsonPropertyName("accounts")]
	public List<Account> Accounts { get; init; } = [];

	[JsonPropertyName("pickupDetails")]
	public PickupAddress PickupDetails { get; init; } = new();

	[JsonPropertyName("shipmentDetails")]
	public List<PickupShipmentDetail> ShipmentDetails { get; init; } = [];
}

public record PickupAddress
{
	[JsonPropertyName("postalAddress")]
	public Address Address { get; init; } = new();

	[JsonPropertyName("contactInformation")]
	public Contact Contact { get; init; } = new();
}

public record PickupShipmentDetail
{
	[JsonPropertyName("shipmentTrackingNumber")]
	public string ShipmentTrackingNumber { get; init; } = string.Empty;

	[JsonPropertyName("weight")]
	public decimal Weight { get; init; }

	[JsonPropertyName("pieces")]
	public int Pieces { get; init; }
}
