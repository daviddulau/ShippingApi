using ShippingApi.Domain.Entities;

namespace ShippingApi.Services;

public interface ICourierFactory
{
	ICourierManager GetCourier(CourierCode courierCode);
}
