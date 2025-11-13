using Microsoft.EntityFrameworkCore;
using ShippingApi.Domain;
using ShippingApi.Domain.Entities;

namespace ShippingApi.Repositories;

public class AwbRepository(ShippingDbContext context) 
	: IAwbRepository
{
	public async Task SaveAwbIfNotExistsAsync(string awbNumber, int courierCode, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(awbNumber))
		{
			return;
		}

		if (await context.AWBs.AnyAsync(a => a.Number == awbNumber, token))
		{
			return;
		}

		context.AWBs.Add(new AWB
		{
			Number = awbNumber,
			CourierCode = courierCode,
			CreatedAt = DateTime.UtcNow
		});

		await context.SaveChangesAsync(token);
	}

	public async Task<AWB?> GetAwbByNumberAsync(string awbNumber, CancellationToken token)
	{
		return await context.AWBs.FirstOrDefaultAsync(a => a.Number == awbNumber, token);
	}

	public async Task SaveAwbTrackingAsync(AWB awb, string status, string location, CancellationToken token)
	{
		var tracking = new AwbTracking
		{
			AwbId = awb.Id,
			Status = status,
			Location = location,
			CreatedDate = DateTime.UtcNow
		};

		context.AwbTrackings.Add(tracking);
		await context.SaveChangesAsync(token);
	}
}
