using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Services;

/// <summary>
/// Interface that defines the basic courier operations for shipping and tracking
/// </summary>
public interface ICourierManager
{
    /// <summary>
    /// Get shipping rates based on the request parameters.
    /// </summary>
    Task<RateResponse> GetRateAsync(RateRequest request, CancellationToken cancellationToken);

    Task<ShipmentResult> TrackAwb(AutoShippingRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new shipment with the courier
    /// </summary>
    Task<CreateShipmentResponse> CreateShippingAsync(CreateShipmentRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Generates and retrieves the shipping label for a shipment
    /// </summary>
    Task<dynamic> GetShippingLabelAsync(dynamic awb, CancellationToken cancellationToken);

    /// <summary>
    /// Tracks a shipment by its AWB number
    /// </summary>
    Task<dynamic> TrackShipmentByAwbAsync(string awb, CancellationToken cancellationToken);

    /// <summary>
    /// Create a new pickup with the courier
    /// </summary>
    Task<PickupResponse> CreatePickupAsync(PickupRequest request, CancellationToken cancellationToken);
}
