using System.Text.Json.Serialization;

namespace ShippingApi.Services.Generics.Dtos;
 public class ShipmentResult
{
    [JsonPropertyName("shipments")]
    public List<Shipment> Shipments { get; set; } = [];
}

public class Shipment
{
    [JsonPropertyName("shipmentTrackingNumber")]
    public string? ShipmentTrackingNumber { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    // kept as string for robustness; convert to DateTime with converter if needed
    [JsonPropertyName("shipmentTimestamp")]
    public string? ShipmentTimestamp { get; set; }

    [JsonPropertyName("productCode")]
    public string? ProductCode { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("shipperDetails")]
    public TrackingPartyDetails? ShipperDetails { get; set; }

    [JsonPropertyName("receiverDetails")]
    public TrackingPartyDetails? ReceiverDetails { get; set; }

    [JsonPropertyName("totalWeight")]
    public decimal? TotalWeight { get; set; }

    [JsonPropertyName("unitOfMeasurements")]
    public string? UnitOfMeasurements { get; set; }

    [JsonPropertyName("shipperReferences")]
    public List<ReferenceItem>? ShipperReferences { get; set; }

    [JsonPropertyName("events")]
    public List<EventItem>? Events { get; set; }

    [JsonPropertyName("numberOfPieces")]
    public int? NumberOfPieces { get; set; }

    [JsonPropertyName("pieces")]
    public List<Piece>? Pieces { get; set; }

    [JsonPropertyName("estimatedDeliveryDate")]
    public string? EstimatedDeliveryDate { get; set; }

    [JsonPropertyName("childrenShipmentIdentificationNumbers")]
    public List<string>? ChildrenShipmentIdentificationNumbers { get; set; }
}

public class TrackingPartyDetails
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("postalAddress")]
    public PostalAddress? PostalAddress { get; set; }

    [JsonPropertyName("serviceArea")]
    public List<ServiceAreaItem>? ServiceArea { get; set; }

    [JsonPropertyName("accountNumber")]
    public string? AccountNumber { get; set; }
}

public class PostalAddress
{
    [JsonPropertyName("cityName")]
    public string? CityName { get; set; }

    [JsonPropertyName("countyName")]
    public string? CountyName { get; set; }

    [JsonPropertyName("postalCode")]
    public string? PostalCode { get; set; }

    [JsonPropertyName("provinceCode")]
    public string? ProvinceCode { get; set; }

    [JsonPropertyName("countryCode")]
    public string? CountryCode { get; set; }
}

public class ServiceAreaItem
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    // Some variants have different optional fields (e.g. outboundSortCode, facilityCode, inboundSortCode)
    [JsonPropertyName("outboundSortCode")]
    public string? OutboundSortCode { get; set; }

    [JsonPropertyName("facilityCode")]
    public string? FacilityCode { get; set; }

    [JsonPropertyName("inboundSortCode")]
    public string? InboundSortCode { get; set; }
}

public class ReferenceItem
{
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("typeCode")]
    public string? TypeCode { get; set; }
}

public class EventItem
{
    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("typeCode")]
    public string? TypeCode { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("serviceArea")]
    public List<ServiceAreaItem>? ServiceArea { get; set; }

    [JsonPropertyName("signedBy")]
    public string? SignedBy { get; set; }
}

public class Piece
{
    [JsonPropertyName("number")]
    public int? Number { get; set; }

    [JsonPropertyName("typeCode")]
    public string? TypeCode { get; set; }

    [JsonPropertyName("shipmentTrackingNumber")]
    public string? ShipmentTrackingNumber { get; set; }

    [JsonPropertyName("trackingNumber")]
    public string? TrackingNumber { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("weight")]
    public decimal? Weight { get; set; }

    [JsonPropertyName("dimensionalWeight")]
    public decimal? DimensionalWeight { get; set; }

    [JsonPropertyName("actualWeight")]
    public decimal? ActualWeight { get; set; }

    [JsonPropertyName("dimensions")]
    public TrackingDimensions? Dimensions { get; set; }

    [JsonPropertyName("actualDimensions")]
    public TrackingDimensions? ActualDimensions { get; set; }

    [JsonPropertyName("unitOfMeasurements")]
    public string? UnitOfMeasurements { get; set; }

    [JsonPropertyName("shipperReferences")]
    public List<ReferenceItem>? ShipperReferences { get; set; }

    [JsonPropertyName("events")]
    public List<EventItem>? Events { get; set; }
}

public class TrackingDimensions
{
    [JsonPropertyName("length")]
    public decimal? Length { get; set; }

    [JsonPropertyName("width")]
    public decimal? Width { get; set; }

    [JsonPropertyName("height")]
    public decimal? Height { get; set; }
}