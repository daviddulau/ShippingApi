using ShippingApi.Domain.Entities;

namespace ShippingApi.Repositories;

public interface IAwbRepository
{
	Task SaveAwbIfNotExistsAsync(string awbNumber, int courierCode, CancellationToken token);
	Task<AWB?> GetAwbByNumberAsync(string awbNumber, CancellationToken token);
	Task SaveAwbTrackingAsync(AWB awb, string status, string location, CancellationToken token);
}
