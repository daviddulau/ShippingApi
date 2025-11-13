using System.Text.Json.Serialization;

namespace ShippingApi.Services.Generics.Dtos;

public record CreateShipmentResponse
{
	[JsonPropertyName("shipmentTrackingNumber")]
	public string? ShipmentTrackingNumber { get; init; }

	[JsonPropertyName("trackingUrl")]
	public string? TrackingUrl { get; init; }

	[JsonPropertyName("dispatchConfirmationNumber")]
	public string? DispatchConfirmationNumber { get; init; }

	[JsonPropertyName("packages")]
	public List<CreatedPackage> Packages { get; init; } = [];

	[JsonPropertyName("documents")]
	public List<Document> Documents { get; init; } = [];

	[JsonPropertyName("onDemandDeliveryURL")]
	public string? OnDemandDeliveryUrl { get; init; }
}

public record CreatedPackage
{
	[JsonPropertyName("trackingNumber")]
	public string TrackingNumber { get; init; } = string.Empty;

	[JsonPropertyName("trackingUrl")]
	public string? TrackingUrl { get; init; }

	[JsonPropertyName("volumetricWeight")]
	public decimal? VolumetricWeight { get; init; }
}

public record Document
{
	[JsonPropertyName("imageFormat")]
	public string ImageFormat { get; init; } = string.Empty;

	[JsonPropertyName("content")]
	public string ContentBase64 { get; init; } = string.Empty;

	[JsonPropertyName("typeCode")]
	public string TypeCode { get; init; } = string.Empty;
}
