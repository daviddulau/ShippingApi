using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ShippingApi.Domain;
using ShippingApi.Domain.Entities;
using ShippingApi.Services.Dhl.Dto;
using ShippingApi.Services.Generics.Dtos;
using System.Net.Http.Json;

namespace ShippingApi.IntegrationTests.Controllers;

public class CourierControllerTests(WebApplicationFactory<Program> factory)
	: IClassFixture<WebApplicationFactory<Program>>
{
	private readonly HttpClient _client = factory.CreateClient();

	[Fact]
	public async Task GetRate_ShouldReturnOk_WhenValidRequest()
	{
		// Arrange
		var courier = "DHL";
		var rateRequest = new RateRequest
		{
			AccountNumber = "123456789",
			OriginCountryCode = "CZ",
			OriginCityName = "Prague",
			DestinationCountryCode = "GB",
			DestinationCityName = "London",
			Weight = 1.5m,
			Length = 30m,
			Width = 20m,
			Height = 10m,
			PlannedShippingDate = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd"),
			IsCustomsDeclarable = false,
			UnitOfMeasurement = "metric",
			RequestEstimatedDeliveryDate = true,
			EstimatedDeliveryDateType = "QDDC",
		};

		var query = new QueryString()
			.Add("courier", courier)
			.Add("AccountNumber", rateRequest.AccountNumber)
			.Add("OriginCountryCode", rateRequest.OriginCountryCode)
			.Add("OriginCityName", rateRequest.OriginCityName)
			.Add("DestinationCountryCode", rateRequest.DestinationCountryCode)
			.Add("DestinationCityName", rateRequest.DestinationCityName)
			.Add("Weight", rateRequest.Weight.ToString())
			.Add("Length", rateRequest.Length.ToString())
			.Add("Width", rateRequest.Width.ToString())
			.Add("Height", rateRequest.Height.ToString())
			.Add("PlannedShippingDate", rateRequest.PlannedShippingDate)
			.Add("IsCustomsDeclarable", rateRequest.IsCustomsDeclarable.ToString())
			.Add("UnitOfMeasurement", rateRequest.UnitOfMeasurement)
			.Add("RequestEstimatedDeliveryDate", rateRequest.RequestEstimatedDeliveryDate.ToString())
			.Add("EstimatedDeliveryDateType", rateRequest.EstimatedDeliveryDateType);

		var url = $"/Courier/GetRate{query}";

		// Act
		var response = await _client.GetAsync(url);

		// Assert
		response.EnsureSuccessStatusCode();
	}

	[Fact]
	public async Task CreateShipping_ShouldReturnOk_WhenValidRequest()
	{
		// Arrange
		var request = new DhlCreateShipmentRequest
		{
			PlannedShippingDateAndTime = DateTime.UtcNow.AddDays(1),
			ProductCode = "D",
			Accounts = [new Account { Number = "123456789" }],
			CustomerDetails = new CustomerDetails
			{
				Shipper = new PartyDetails
				{
					Address = new Address
					{
						CountryCode = "CZ",
						CityName = "Prague",
						AddressLine1 = "V Parku 2308/10"
					},
					Contact = new Contact { PersonName = "John Shipper" }
				},
				Receiver = new PartyDetails
				{
					Address = new Address
					{
						CountryCode = "GB",
						CityName = "London",
						AddressLine1 = "Some Street 1"
					},
					Contact = new Contact { PersonName = "Jane Receiver" }
				}
			},
			Content = new ShipmentContent
			{
				Packages =
				[
					new Package
					{
						Weight = 1.0m,
						Dimensions = new Dimensions { Length = 10m, Width = 10m, Height = 10m }
					}
				],
				IsCustomsDeclarable = false,
				Description = "Test parcel"
			}
		};

		// Act
		var response = await _client.PostAsJsonAsync("/Courier/CreateShipping?courier=DHL", request);

		// Assert
		response.EnsureSuccessStatusCode();
	}

	[Fact]
	public async Task TrackAwb_ShouldPersistTracking_WhenValidRequest()
	{
		// Arrange
		var courier = 1;
		var awbNumber = "1234567890";

		// Seed AWB
		using (var scope = factory.Services.CreateScope())
		{
			var db = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
			db.AWBs.Add(new AWB { Number = awbNumber, CourierCode = courier });
			await db.SaveChangesAsync();
		}

		var request = new AutoShippingRequest { AwbNumber = awbNumber };
		// Act
		var response = await _client.PostAsJsonAsync($"/Courier/TrackAWB?courier={courier}", request);

		// Assert
		response.EnsureSuccessStatusCode();

		using (var scope = factory.Services.CreateScope())
		{
			var db = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
			var tracking = await db.AwbTrackings.AsNoTracking().FirstOrDefaultAsync(t => t.AwbId > 0);
			Assert.NotNull(tracking);
			Assert.False(string.IsNullOrWhiteSpace(tracking.Status));
		}
	}

	[Fact]
	public async Task TrackShipmentByAwb_ShouldPersistTracking_WhenValidRequest()
	{
		// Arrange
		var courier = 1; // dhl
		var awbNumber = "1234567890";

		// Seed
		using (var scope = factory.Services.CreateScope())
		{
			var db = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
			db.AWBs.Add(new AWB 
			{
				Number = awbNumber, 
				CourierCode = courier 
			});
			await db.SaveChangesAsync();
		}

		// Act
		var response = await _client.GetAsync($"/Courier/TrackShipmentByAwb?courier={courier}&awb={awbNumber}");
		response.EnsureSuccessStatusCode();

		// Assert
		using (var scope = factory.Services.CreateScope())
		{
			var db = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
			var tracking = await db.AwbTrackings.AsNoTracking().FirstOrDefaultAsync();
			Assert.NotNull(tracking);
			Assert.False(string.IsNullOrWhiteSpace(tracking.Status));
		}
	}

	[Fact]
	public async Task CreatePickup_ShouldReturnOk_WhenValidRequest()
	{
		// Arrange
		var courier = 1; //dhl

		var pickupRequest = new PickupRequest
		{
			PlannedPickupDateAndTime = DateTime.UtcNow.AddDays(1),
			CloseTime = DateTime.UtcNow.AddDays(1).AddHours(4),
			Accounts =
			[
				new Account 
				{
					Number = "123456789" 
				}
			],
			PickupDetails = new PickupAddress
			{
				Address = new Address
				{
					CountryCode = "CZ",
					PostalCode = "11000",
					CityName = "Prague",
					AddressLine1 = "Main Street 1"
				},
				Contact = new Contact
				{
					PersonName = "I Am Fan",
					PhoneNumber = "+420123456789",
					EmailAddress = "test@test.com"
				}
			},
			ShipmentDetails =
			[
				new PickupShipmentDetail
				{
					ShipmentTrackingNumber = "JD014600006041204011",
					Weight = 1.0m,
					Pieces = 1
				}
			]
		};

		// Act
		var response = await _client.PostAsJsonAsync($"/Courier/CreatePickup?courier={courier}", pickupRequest);

		// Assert
		response.EnsureSuccessStatusCode();

		var result = await response.Content.ReadFromJsonAsync<PickupResponse>();
		Assert.NotNull(result);
		Assert.True(result?.DispatchConfirmationNumbers is { Count: > 0 } || result?.PickupDetails != null);
	}

	[Fact]
	public async Task GetShippingLabel_ShouldReturnPdf_WhenValidAwb()
	{
		// Arrange
		var courier = 1; // dhl
		var awbNumber = "1234567890";

		// Seed an AWB in the DB
		using (var scope = factory.Services.CreateScope())
		{
			var db = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
			db.AWBs.Add(new AWB { Number = awbNumber, CourierCode = courier });
			await db.SaveChangesAsync();
		}

		// Act
		var response = await _client.GetAsync($"/Courier/GetShippingLabel?courier={courier}&awb={awbNumber}");

		// Assert
		response.EnsureSuccessStatusCode();
		Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);

		var bytes = await response.Content.ReadAsByteArrayAsync();
		Assert.NotEmpty(bytes);
		// basic check for a PDF header
		Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(bytes.AsSpan(0, 4)));
	}

}
