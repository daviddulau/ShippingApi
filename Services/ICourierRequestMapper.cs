using ShippingApi.Domain.Entities;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Services;

public interface ICourierRequestMapper
{
	object MapRateRequest(CourierCode courier, RateRequest request);
	object MapShipmentRequest(CourierCode courier, CreateShipmentRequest request);
	object MapPickupRequest(CourierCode courier, PickupRequest request);
}
