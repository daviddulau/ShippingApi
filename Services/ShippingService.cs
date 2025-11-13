using ShippingApi.Domain.Entities;
using ShippingApi.Repositories;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Services;

public class ShippingService(ICourierFactory courierFactory, IAwbRepository awbRepo)
	: IShippingService
{
	public async Task<RateResponse> GetRatesForCourierAsync(CourierCode courier, dynamic request, CancellationToken token = default)
	{
		var manager = courierFactory.GetCourier(courier);
		var result = await manager.GetRateAsync(request, token);
		return result;
	}

	public async Task<PickupResponse> CreatePickupAsync(CourierCode courier, PickupRequest request, CancellationToken token = default)
	{
		var manager = courierFactory.GetCourier(courier);
		var result = await manager.CreatePickupAsync(request, token);
		return result;
	}

	public async Task<CreateShipmentResponse> CreateShippingAsync(CourierCode courier, CreateShipmentRequest request, CancellationToken token = default)
	{
		var manager = courierFactory.GetCourier(courier);
		var response = await manager.CreateShippingAsync(request, token);

		if (!string.IsNullOrEmpty(response.ShipmentTrackingNumber))
		{
			await awbRepo.SaveAwbIfNotExistsAsync(response.ShipmentTrackingNumber, (int)courier, token);
		}

		return response;
	}

	public async Task<dynamic> TrackAwbAsync(CourierCode courier, dynamic request, CancellationToken token = default)
	{
		string? awbNumber = Convert.ToString(request?.AwbNumber);
		if (string.IsNullOrWhiteSpace(awbNumber))
		{
			throw new ArgumentException("AWB number is missing in request.");
		}

		var manager = courierFactory.GetCourier(courier);
		var trackingResult = await manager.TrackAwb(request, token);

		var awb = await awbRepo.GetAwbByNumberAsync(awbNumber, token)
				  ?? throw new InvalidOperationException($"AWB with number {awbNumber} not found.");
		
		if (trackingResult == null || trackingResult.Shipments == null || trackingResult.Shipments.Count == 0)
		{
			throw new InvalidOperationException("Tracking result is null or contains no shipments.");
		}

		var shipment = (trackingResult as ShipmentResult)!.Shipments.First();

		string status = shipment.Status ?? 
			shipment.Events?
			.FirstOrDefault()?.Description ?? "Unknown";

		string location = shipment.Events?
			.FirstOrDefault()?.ServiceArea?
			.FirstOrDefault()?.Description ?? "N/A";

		await awbRepo.SaveAwbTrackingAsync(awb, status, location, token);

		return trackingResult;
	}

	public async Task<dynamic> TrackShipmentByAwbAsync(CourierCode courier, string awb, CancellationToken token = default)
	{
		if (string.IsNullOrWhiteSpace(awb))
		{
			throw new ArgumentException("AWB number cannot be empty.");
		}

		var manager = courierFactory.GetCourier(courier);
		var trackingResult = await manager.TrackShipmentByAwbAsync(awb, token);

		var awbEntity = await awbRepo.GetAwbByNumberAsync(awb, token)
						  ?? throw new InvalidOperationException($"AWB with number {awb} not found.");

		if (trackingResult == null || trackingResult.Shipments == null || trackingResult.Shipments.Count == 0)
		{
			throw new InvalidOperationException("Tracking result is null or contains no shipments.");
		}

		var shipment = (trackingResult as ShipmentResult)!.Shipments.First();

		string status = shipment.Status ??
			shipment.Events?
			.FirstOrDefault()?.Description ?? "Unknown";

		string location = shipment.Events?
			.FirstOrDefault()?.ServiceArea?
			.FirstOrDefault()?.Description ?? "N/A";

		await awbRepo.SaveAwbTrackingAsync(awbEntity, status, location, token);

		return trackingResult;
	}

	public async Task<dynamic> GetShippingLabelAsync(CourierCode courier, dynamic awb, CancellationToken token = default)
	{
		var manager = courierFactory.GetCourier(courier);
		return await manager.GetShippingLabelAsync(awb, token);
	}

}