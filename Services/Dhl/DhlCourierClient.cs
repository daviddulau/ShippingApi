using ShippingApi.Services.Dhl.Dto;
using ShippingApi.Services.Generics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;

namespace ShippingApi.Services.Dhl;

internal sealed class DhlCourierClient(CourierConfiguration settings, IHttpClientFactory clientFactory)
{
	private HttpClient CreateClient()
	{
		var client = clientFactory.CreateClient("DHL");
		client.BaseAddress = new Uri(settings.BaseUrl.TrimEnd('/') + "/");
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", settings.ApiKey);
		client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		return client;
	}

	public async Task<DhlRateResponse> GetRateAsync(DhlRateRequest request, CancellationToken token = default)
	{
		var client = CreateClient();
		var url = BuildRateQuery(request);
		using var httpReq = new HttpRequestMessage(HttpMethod.Get, $"rates?{url}");
		DhlHttpHelper.AddDefaultHeaders(httpReq);
		return await SendAsync<DhlRateResponse>(client, httpReq, token);
	}

	public async Task<DhlCreateShipmentResponse> CreateShippingAsync(DhlCreateShipmentRequest request, CancellationToken token)
	{
		var client = CreateClient();
		using var httpReq = new HttpRequestMessage(HttpMethod.Post, "shipments")
		{
			Content = DhlHttpHelper.SerializeJson(request)
		};
		DhlHttpHelper.AddDefaultHeaders(httpReq);
		return await SendAsync<DhlCreateShipmentResponse>(client, httpReq, token);
	}

	public async Task<DhlPickupResponse> CreatePickupAsync(DhlPickupRequest request, CancellationToken token)
	{
		var client = CreateClient();
		using var httpReq = new HttpRequestMessage(HttpMethod.Post, "pickups")
		{
			Content = DhlHttpHelper.SerializeJson(request)
		};
		DhlHttpHelper.AddDefaultHeaders(httpReq);
		return await SendAsync<DhlPickupResponse>(client, httpReq, token);
	}

	public async Task<DhlShipmentResult> TrackShipmentByAwbAsync(string awb, CancellationToken token)
	{
		var client = CreateClient();
		var query = "trackingView=all&levelOfDetail=all&requestControlledAccessDataCodes=false&requestGMTOffsetPerEvent=false";
		using var httpReq = new HttpRequestMessage(HttpMethod.Get, $"shipments/{Uri.EscapeDataString(awb)}/tracking?{query}");
		DhlHttpHelper.AddDefaultHeaders(httpReq);
		return await SendAsync<DhlShipmentResult>(client, httpReq, token);
	}

	public async Task<DhlShipmentResult> TrackAwb(DhlAutoShippingRequest request, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(request.AwbNumber))
		{
			throw new ArgumentException("AWB number cannot be null or empty.");
		}

		var client = CreateClient();
		var query = "trackingView=all&levelOfDetail=all";
		using var httpReq = new HttpRequestMessage(HttpMethod.Get, $"shipments/{Uri.EscapeDataString(request.AwbNumber)}/tracking?{query}");
		DhlHttpHelper.AddDefaultHeaders(httpReq);
		return await SendAsync<DhlShipmentResult>(client, httpReq, token);
	}

	public async Task<dynamic> GetShippingLabelAsync(string awb, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(awb))
		{
			throw new ArgumentException("AWB cannot be null or empty.", nameof(awb));
		}

		var client = CreateClient();
		var url = $"shipments/{settings.AccountNumber}/get-image?{BuildGetImageQuery(awb)}";
		using var httpReq = new HttpRequestMessage(HttpMethod.Get, url);
		DhlHttpHelper.AddDefaultHeaders(httpReq);
		using var resp = await client.SendAsync(httpReq, token);
		return await resp.Content.ReadAsStringAsync(token);
	}

	private static async Task<T> SendAsync<T>(HttpClient client, HttpRequestMessage req, CancellationToken token)
	{
		using var resp = await client.SendAsync(req, token);
		return await DhlHttpHelper.ReadJsonAsync<T>(resp, DhlHttpHelper.GetOptions<T>(), token);
	}

	private static string BuildRateQuery(DhlRateRequest req)
	{
		var sb = new StringBuilder();

		add(sb, "accountNumber", req.AccountNumber);
		add(sb, "originCountryCode", req.OriginCountryCode);
		add(sb, "originPostalCode", req.OriginPostalCode);
		add(sb, "originCityName", req.OriginCityName);
		add(sb, "destinationCountryCode", req.DestinationCountryCode);
		add(sb, "destinationPostalCode", req.DestinationPostalCode);
		add(sb, "destinationCityName", req.DestinationCityName);
		add(sb, "weight", toDecimal(req.Weight));
		add(sb, "length", toDecimal(req.Length));
		add(sb, "width", toDecimal(req.Width));
		add(sb, "height", toDecimal(req.Height));
		add(sb, "plannedShippingDate", req.PlannedShippingDate);
		add(sb, "isCustomsDeclarable", req.IsCustomsDeclarable ? "true" : "false");
		add(sb, "unitOfMeasurement", req.UnitOfMeasurement);
		if (req.RequestEstimatedDeliveryDate.HasValue)
		{
			add(sb, "requestEstimatedDeliveryDate", req.RequestEstimatedDeliveryDate.Value ? "true" : "false");
		}

		add(sb, "estimatedDeliveryDateType", req.EstimatedDeliveryDateType);
		return sb.ToString();
	}

	private static string BuildGetImageQuery(string shipperAccountNumber)
	{
		var sb = new StringBuilder();

		add(sb, "shipperAccountNumber", shipperAccountNumber);
		add(sb, "typeCode", "waybill");
		add(sb, "pickupYearAndMonth", "2020-06");
		add(sb, "encodingFormat", "pdf");
		add(sb, "allInOnePDF", "false");
		add(sb, "compressedPackage", "false");

		return sb.ToString();
	}


	#region local helpers

	private static string toDecimal(decimal n) => n.ToString(CultureInfo.InvariantCulture);

	private static void add(StringBuilder sb, string k, string? v)
	{
		if (string.IsNullOrWhiteSpace(v))
		{
			return;
		}

		if (sb.Length > 0)
		{
			sb.Append('&');
		}

		sb.Append(Uri.EscapeDataString(k))
		  .Append('=')
		  .Append(Uri.EscapeDataString(v));
	}

	#endregion
}
