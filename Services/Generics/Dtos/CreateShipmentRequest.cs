using System.Text.Json.Serialization;

namespace ShippingApi.Services.Generics.Dtos;

public record CreateShipmentRequest
{
	[JsonPropertyName("plannedShippingDateAndTime")]
	public DateTime PlannedShippingDateAndTime { get; init; }

	[JsonPropertyName("pickup")]
	public PickupDetails Pickup { get; init; } = new();

	[JsonPropertyName("productCode")]
	public string ProductCode { get; init; } = string.Empty;

	[JsonPropertyName("accounts")]
	public List<Account> Accounts { get; init; } = [];

	[JsonPropertyName("customerDetails")]
	public CustomerDetails CustomerDetails { get; init; } = new();

	[JsonPropertyName("content")]
	public ShipmentContent Content { get; init; } = new();
}

public record PickupDetails
{
	[JsonPropertyName("isRequested")]
	public bool IsRequested { get; init; } = true;
}

public record Account
{
	[JsonPropertyName("number")]
	public string Number { get; init; } = string.Empty;

	[JsonPropertyName("typeCode")]
	public string TypeCode { get; init; } = "shipper";
}

public record CustomerDetails
{
	[JsonPropertyName("shipperDetails")]
	public PartyDetails Shipper { get; init; } = new();

	[JsonPropertyName("receiverDetails")]
	public PartyDetails Receiver { get; init; } = new();
}

public record PartyDetails
{
	[JsonPropertyName("postalAddress")]
	public Address Address { get; init; } = new();

	[JsonPropertyName("contactInformation")]
	public Contact Contact { get; init; } = new();
}

public record Address
{
	[JsonPropertyName("countryCode")]
	public string CountryCode { get; init; } = string.Empty;

	[JsonPropertyName("postalCode")]
	public string PostalCode { get; init; } = string.Empty;

	[JsonPropertyName("cityName")]
	public string CityName { get; init; } = string.Empty;

	[JsonPropertyName("addressLine1")]
	public string AddressLine1 { get; init; } = string.Empty;
}

public record Contact
{
	[JsonPropertyName("personName")]
	public string PersonName { get; init; } = string.Empty;

	[JsonPropertyName("phoneNumber")]
	public string PhoneNumber { get; init; } = string.Empty;

	[JsonPropertyName("emailAddress")]
	public string EmailAddress { get; init; } = string.Empty;
}

public record ShipmentContent
{
	[JsonPropertyName("packages")]
	public List<Package> Packages { get; init; } = [];

	[JsonPropertyName("isCustomsDeclarable")]
	public bool IsCustomsDeclarable { get; init; }

	[JsonPropertyName("description")]
	public string Description { get; init; } = string.Empty;

	[JsonPropertyName("incoterm")]
	public string Incoterm { get; init; } = "DAP";

	[JsonPropertyName("unitOfMeasurement")]
	public string UnitOfMeasurement { get; init; } = "metric";
}

public record Package
{
	[JsonPropertyName("weight")]
	public decimal Weight { get; init; }

	[JsonPropertyName("dimensions")]
	public Dimensions Dimensions { get; init; } = new();
}

public record Dimensions
{
	[JsonPropertyName("length")]
	public decimal Length { get; init; }

	[JsonPropertyName("width")]
	public decimal Width { get; init; }

	[JsonPropertyName("height")]
	public decimal Height { get; init; }
}
