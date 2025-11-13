using ShippingApi.Domain.Entities;
using ShippingApi.Services.Generics.Dtos;
using System.Text.Json.Serialization;

namespace ShippingApi.Services.Dhl.Dto;
 public class DhlShipmentResult : ShipmentResult
{
	[JsonPropertyName("courierCode")]
	public CourierCode CourierCode { get; } = CourierCode.DHL;
}