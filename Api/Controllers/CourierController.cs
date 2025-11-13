using Microsoft.AspNetCore.Mvc;
using ShippingApi.Domain.Entities;
using ShippingApi.Services;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CourierController(
	ILogger<CourierController> logger,
	IShippingService shippingService)
	: ControllerBase
{
	/// <summary>
	/// Retrieve rates for a one piece of shipment
	/// </summary>
	/// <param name="courier">Courier code</param>
	/// <param name="rateRequest">Rate request</param>
	/// <returns>Rate for shipment</returns>
	[HttpGet]
	public async Task<IActionResult> GetRate(
		[FromQuery] CourierCode courier,
		[FromQuery] RateRequest rateRequest)
	{
		var cancelationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

		try
		{
			var result = await shippingService
				.GetRatesForCourierAsync(courier, rateRequest, cancelationToken);

			return Ok(result);
		}
		catch (OperationCanceledException)
		{
			logger.LogWarning("GetRate operation was cancelled for courier {Courier}", courier);
			return StatusCode(400);
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to get rates for courier {Courier}", courier);
			return StatusCode(500, new { error = "Failed to get rates", details = ex.Message });
		}
	}

    /// <summary>
    /// Track a shipment by AWB
    /// </summary>
    /// <param name="courier">Courier code</param>
    /// <param name="awb">AWB</param>
    /// <returns>Track shipment collection</returns>
    [HttpGet]
	public async Task<IActionResult> TrackShipmentByAwb(
		[FromQuery] CourierCode courier,
		[FromQuery] string awb)
	{
		var cancelationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

		try
		{
			var result = await shippingService
				.TrackShipmentByAwbAsync(courier, awb, cancelationToken);

			return Ok(result);
		}
		catch (OperationCanceledException)
		{
            logger.LogWarning("Track Shipment by AWB was cancelled for courier {Courier}", courier);
			return StatusCode(400);
		}
		catch (Exception ex)
		{
            logger.LogError(ex, "Failed to track shipment by AWB for courier {Courier}", courier);
            return StatusCode(500, new { error = "Failed to track shipment by awb", details = ex.Message });
		}
	}

    /// <summary>
    /// Track AWB
    /// </summary>
    /// <param name="courier">Courier code</param>
    /// <param name="request">AWB</param>
    /// <returns>Status information about a shipment</returns>
    [HttpPost]
	public async Task<IActionResult> TrackAWB(
		[FromQuery] CourierCode courier,
		[FromBody] AutoShippingRequest request)
	{
		var token = HttpContext?.RequestAborted ?? CancellationToken.None;

		try
		{
			var result = await shippingService
				.TrackAwbAsync(courier, request, token);
			return Ok(result);
		}
		catch (OperationCanceledException)
		{
			logger.LogWarning("Track AWB (detailed) operation was cancelled for courier {Courier}", courier);
			return StatusCode(400);
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to track AWB (detailed) for courier {Courier}", courier);
			return StatusCode(500, new { error = "Failed to track AWB (detailed)", details = ex.Message });
		}
	}

    /// <summary>
    /// Create a pickup booking request
    /// </summary>
    /// <param name="courier">Courier code</param>
    /// <param name="pickupRequest">Pickup request information</param>
    /// <returns>Pickup details</returns>
    [HttpPost]
    public async Task<IActionResult> CreatePickup(
		[FromQuery] CourierCode courier, 
		[FromBody] PickupRequest pickupRequest)
    {
        var cancelationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

        try
        {
            var result = await shippingService
				.CreatePickupAsync(courier, pickupRequest, cancelationToken);

            return Ok(result);
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Create pickup operation was cancelled for courier {Courier}", courier);
            return StatusCode(400);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create pickup for courier {Courier}", courier);
            return StatusCode(500, new { error = "Failed to create pickup", details = ex.Message });
        }
    }

    /// <summary>
    /// Create shipment 
    /// </summary>
    /// <param name="courier">Courier code</param>
    /// <param name="createShipmentRequest">Shipment request</param>
    /// <returns>Shipment details</returns>
    [HttpPost]
	public async Task<IActionResult> CreateShipping(
		[FromQuery] CourierCode courier,
		[FromBody] CreateShipmentRequest createShipmentRequest)
	{
		var cancelationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

		try
		{
			var result = await shippingService
				.CreateShippingAsync(courier, createShipmentRequest, cancelationToken);

			return Ok(result);
		}
		catch (OperationCanceledException)
		{
            logger.LogWarning("Create Shipping operation was cancelled for courier {Courier}", courier);
			return StatusCode(400);
		}
		catch (Exception ex)
		{
            logger.LogError(ex, "Failed to create shipment for courier {Courier}", courier);
            return StatusCode(500, new { error = "Failed to create shipment", details = ex.Message });
		}
	}

    /// <summary>
    /// Get shipping label
    /// </summary>
    /// <param name="courier">Courier code</param>
    /// <param name="awb">AWB</param>
    /// <returns>Shipping label image</returns>
    [HttpGet]
	public async Task<IActionResult> GetShippingLabel(
	[FromQuery] CourierCode courier,
	[FromQuery] string awb)
	{
		try
		{
			var bytes = await shippingService.GetShippingLabelAsync(courier, awb);
			var result = File(bytes, "application/pdf", $"{awb}-label.pdf");
			return result;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to retrieve shipping label for courier {Courier}", courier);
			return StatusCode(500, new { error = ex.Message });
		}
	}
}