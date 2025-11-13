namespace ShippingApi.Domain.Entities;

public class AWB
{
	public long Id { get; set; }
	public string Number { get; set; } = string.Empty;
	public int CourierCode { get; set; } = 0;
	public double? Price { get; set; } = 0;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
