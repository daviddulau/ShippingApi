namespace ShippingApi.Domain.Entities;

public class AwbTracking
{
	public long Id { get; set; }
	public long AwbId { get; set; }
	public string Status { get; set; } = string.Empty;
	public string Location { get; set; } = string.Empty;
	public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

	public AWB Awb { get; set; } = default!;
}
