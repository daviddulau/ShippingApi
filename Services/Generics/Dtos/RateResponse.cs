namespace ShippingApi.Services.Generics.Dtos;

public class RateResponse
{
	public List<RateProduct>? Products { get; set; }
	public List<ExchangeRate> ExchangeRates { get; set; } = [];
	public List<string> Warnings { get; set; } = [];
}
public class RateProduct
{
	public string? ProductName { get; set; }
	public string? ProductCode { get; set; }
	public string? LocalProductCode { get; set; }
	public string? NetworkTypeCode { get; set; }
	public bool? IsCustomerAgreement { get; set; }
	public Weight? Weight { get; set; }


	public List<TotalPrice>? TotalPrice { get; set; } = [];
	public List<TotalPriceBreakdown> TotalPriceBreakdown { get; set; } = [];
	public List<DetailedPriceBreakdown> DetailedPriceBreakdown { get; set; } = [];

	public PickupCapabilities? PickupCapabilities { get; set; }
	public DeliveryCapabilities? DeliveryCapabilities { get; set; }

	public List<Item> Items { get; set; } = [];
	public string? PricingDate { get; set; }
}

public class Weight
{
	public decimal? Volumetric { get; set; }
	public decimal? Provided { get; set; }
	public string? UnitOfMeasurement { get; set; }
}

public class TotalPrice
{
	public string? CurrencyType { get; set; }
	public string? PriceCurrency { get; set; }
	public decimal? Price { get; set; }
}

public class TotalPriceBreakdown
{
	public string? CurrencyType { get; set; }
	public string? PriceCurrency { get; set; }
	public List<PriceBreakdown> PriceBreakdown { get; set; } = [];
}

public class PriceBreakdown
{
	public string? TypeCode { get; set; }
	public decimal? Price { get; set; }
}

public class DetailedPriceBreakdown
{
	public string? CurrencyType { get; set; }
	public string? PriceCurrency { get; set; }
	public List<Breakdown> Breakdown { get; set; } = [];
}

public class Breakdown
{
	public string? Name { get; set; }
	public string? ServiceCode { get; set; }
	public string? LocalServiceCode { get; set; }
	public string? TypeCode { get; set; }
	public string? ServiceTypeCode { get; set; }
	public decimal? Price { get; set; }
	public string? PriceCurrency { get; set; }
	public bool? IsCustomerAgreement { get; set; }
	public bool? IsMarketedService { get; set; }
	public bool? IsBillingServiceIndicator { get; set; }
	public List<PriceComponent> PriceBreakdown { get; set; } = [];
}

public class PriceComponent
{
	public string? PriceType { get; set; }
	public string? TypeCode { get; set; }
	public decimal? Price { get; set; }
	public decimal? Rate { get; set; }
	public decimal? BasePrice { get; set; }
}

public class PickupCapabilities
{
	public bool? NextBusinessDay { get; set; }
	public string? LocalCutoffDateAndTime { get; set; }
	public string? GMTCutoffTime { get; set; }
	public string? PickupEarliest { get; set; }
	public string? PickupLatest { get; set; }
	public string? OriginServiceAreaCode { get; set; }
	public string? OriginFacilityAreaCode { get; set; }
	public int? PickupAdditionalDays { get; set; }
	public int? PickupDayOfWeek { get; set; }
}

public sealed class DeliveryCapabilities
{
	public string? DeliveryTypeCode { get; set; }
	public string? EstimatedDeliveryDateAndTime { get; set; }
	public string? DestinationServiceAreaCode { get; set; }
	public string? DestinationFacilityAreaCode { get; set; }
	public int? DeliveryAdditionalDays { get; set; }
	public int? DeliveryDayOfWeek { get; set; }
	public int? TotalTransitDays { get; set; }
}

public class Item
{
	public int? Number { get; set; }
	public List<Breakdown> Breakdown { get; set; } = [];
}

public sealed class ExchangeRate
{
	public decimal? CurrentExchangeRate { get; set; }
	public string? Currency { get; set; }
	public string? BaseCurrency { get; set; }
}

