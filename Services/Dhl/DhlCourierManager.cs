using AutoMapper;
using ShippingApi.Services.Dhl.Dto;
using ShippingApi.Services.Generics;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Services.Dhl;

public class DhlCourierManager(
	CourierConfiguration config,
	IHttpClientFactory clientFactory,
	IMapper mapper)
	: ICourierManager
{
	private readonly DhlCourierClient _client = new(config, clientFactory);

	public async Task<RateResponse> GetRateAsync(RateRequest request, CancellationToken token)
	{
		var mapped = mapper.Map<DhlRateRequest>(request);
		var result = await _client.GetRateAsync(mapped, token);
		var mappedResult = mapper.Map<RateResponse>(result);
		return mappedResult;
	}

	public async Task<CreateShipmentResponse> CreateShippingAsync(CreateShipmentRequest request, CancellationToken token)
	{
		var mapped = mapper.Map<DhlCreateShipmentRequest>(request);
		var result = await _client.CreateShippingAsync(mapped, token);
		var mappedResult = mapper.Map<CreateShipmentResponse>(result);
		return mappedResult;
	}

	public async Task<PickupResponse> CreatePickupAsync(PickupRequest request, CancellationToken token)
	{
		var mapped = mapper.Map<DhlPickupRequest>(request);
		var result = await _client.CreatePickupAsync(mapped, token);
		var mappedResult = mapper.Map<PickupResponse>(result);
		return mappedResult;
	}

	public async Task<dynamic> TrackShipmentByAwbAsync(string awb, CancellationToken token)
	{
		var result = await _client.TrackShipmentByAwbAsync(awb, token);
		var mappedResult = mapper.Map<ShipmentResult>(result);
		return mappedResult;
	}

	public async Task<dynamic> GetShippingLabelAsync(dynamic awb, CancellationToken token)
	{
		string awbNumber = awb?.ToString() ?? throw new ArgumentNullException(nameof(awb));
		var bytes = await _client.GetShippingLabelAsync(awbNumber, token);
		return bytes;
	}

	public async Task<ShipmentResult> TrackAwb(AutoShippingRequest request, CancellationToken token)
	{
		var mapped = mapper.Map<DhlAutoShippingRequest>(request);
		var result = await _client.TrackAwb(mapped, token);
		var mappedResult = mapper.Map<ShipmentResult>(result);
		return mappedResult;
	}
}
