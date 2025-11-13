using ShippingApi.Domain.Entities;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Services;

/// <summary>
/// Application-level service that dispatches shipping-related calls to the correct courier implementation.
/// The controller passes <see cref="CourierCode"/> to select the courier implementation.
/// </summary>
public interface IShippingService
{
    /// <summary>
    /// Get shipping rates for the specified courier.
    /// </summary>
    Task<RateResponse> GetRatesForCourierAsync(
        CourierCode courier,
        dynamic request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Track an AWB using a courier-specific request model (keeps the controller signature stable).
    /// </summary>
    Task<dynamic> TrackAwbAsync(
        CourierCode courier,
        dynamic request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a pickup request with the selected courier.
    /// </summary>
    Task<PickupResponse> CreatePickupAsync(
        CourierCode courier,
        PickupRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a shipping (package/label) with the selected courier.
    /// </summary>
    Task<CreateShipmentResponse> CreateShippingAsync(
        CourierCode courier,
        CreateShipmentRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Track a shipment by AWB (string) for the selected courier.
    /// </summary>
    Task<dynamic> TrackShipmentByAwbAsync(
        CourierCode courier,
        string awb,
        CancellationToken cancellationToken = default);

	/// <summary>
	/// Get a shipment label for the specified AWB from the selected courier.
	/// </summary>
	Task<dynamic> GetShippingLabelAsync(
        CourierCode courier, 
        dynamic awb, 
        CancellationToken cancellationToken = default);

}
