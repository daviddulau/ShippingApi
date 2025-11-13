namespace ShippingApi.Services.Generics.Dtos;

public class RateRequest
{
	// required
	public string AccountNumber { get; set; } = default!;
	public string OriginCountryCode { get; set; } = default!;
	public string OriginCityName { get; set; } = default!;
	public string DestinationCountryCode { get; set; } = default!;
	public string DestinationCityName { get; set; } = default!;
	public decimal Weight { get; set; }
	public decimal Length { get; set; }
	public decimal Width { get; set; }
	public decimal Height { get; set; }
	public string PlannedShippingDate { get; set; } = default!;
	public bool IsCustomsDeclarable { get; set; }
	public string UnitOfMeasurement { get; set; } = "metric";


	//optional
	public string? OriginPostalCode { get; set; } = string.Empty;
	public string? DestinationPostalCode { get; set; } = string.Empty;
	public bool? NextBusinessDay { get; set; }
	public bool? StrictValidation { get; set; }
	public bool? GetAllValueAddedServices { get; set; }
	public bool? RequestEstimatedDeliveryDate { get; set; }
	public string? EstimatedDeliveryDateType { get; set; } = string.Empty;
}
