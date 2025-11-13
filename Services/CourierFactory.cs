using ShippingApi.Domain.Entities;
using ShippingApi.Services.Dhl;

namespace ShippingApi.Services;

public class CourierFactory(IServiceProvider provider)
	: ICourierFactory
{
	public ICourierManager GetCourier(CourierCode courierCode)
		=>
		courierCode switch
		{
			CourierCode.DHL => provider.GetRequiredService<DhlCourierManager>(),
			_ => throw new NotSupportedException($"Courier '{courierCode}' not supported.")
		};
}
