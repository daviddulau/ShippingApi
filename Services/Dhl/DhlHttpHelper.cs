using System.Text;
using System.Text.Json;

namespace ShippingApi.Services.Dhl;

internal static class DhlHttpHelper
{
	internal static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNamingPolicy = null
	};

	internal static void AddDefaultHeaders(HttpRequestMessage req)
	{
		req.Headers.TryAddWithoutValidation("Message-Reference", Guid.NewGuid().ToString("N"));
		req.Headers.TryAddWithoutValidation("Message-Reference-Date", DateTime.UtcNow.ToString("o"));
		req.Headers.TryAddWithoutValidation("Plugin-Version", "3.1.0");
		req.Headers.TryAddWithoutValidation("x-version", "3.1.0");
	}

	internal static StringContent SerializeJson(object data) =>
		new(JsonSerializer.Serialize(data, JsonOptions), Encoding.UTF8, "application/json");

	internal static JsonSerializerOptions GetOptions<T>()
	{
		return new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
	}

	internal static async Task<T> ReadJsonAsync<T>(HttpResponseMessage resp, JsonSerializerOptions options, CancellationToken token)
	{
		var content = await resp.Content
			.ReadAsStringAsync(token);
		if (!resp.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"DHL {resp.RequestMessage?.Method} {resp.RequestMessage?.RequestUri} failed " +
										   $"{(int)resp.StatusCode} {resp.ReasonPhrase}: {content}");
		}

		return JsonSerializer.Deserialize<T>(content, options)
			   ?? throw new InvalidOperationException("Response content was null or invalid.");
	}
}
