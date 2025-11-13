using AutoMapper;
using ShippingApi.Domain.Entities;
using ShippingApi.Services.Dhl.Dto;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Services;

public class CourierRequestMapper(IMapper mapper) : ICourierRequestMapper
{
	public object MapRateRequest(CourierCode courier, RateRequest req) => courier switch
	{
		CourierCode.DHL => mapper.Map<DhlRateRequest>(req),
		_ => throw new NotSupportedException($"Rate mapping for {courier} not implemented.")
	};

	public object MapShipmentRequest(CourierCode courier, CreateShipmentRequest req) => courier switch
	{
		CourierCode.DHL => mapper.Map<DhlCreateShipmentRequest>(req),
		_ => throw new NotSupportedException($"Shipment mapping for {courier} not implemented.")
	};

	public object MapPickupRequest(CourierCode courier, PickupRequest req) => courier switch
	{
		CourierCode.DHL => mapper.Map<DhlPickupRequest>(req),
		_ => throw new NotSupportedException($"Pickup mapping for {courier} not implemented.")
	};
}
