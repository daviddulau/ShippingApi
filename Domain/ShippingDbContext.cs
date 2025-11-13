using Microsoft.EntityFrameworkCore;
using ShippingApi.Domain.Entities;

namespace ShippingApi.Domain;

public class ShippingDbContext(DbContextOptions<ShippingDbContext> options) 
	: DbContext(options)
{
	public DbSet<AWB> AWBs => Set<AWB>();
	public DbSet<AwbTracking> AwbTrackings => Set<AwbTracking>();


	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<AWB>(entity =>
		{
			entity.ToTable("AWBs");
			entity.HasKey(x => x.Id);

			entity.Property(x => x.Number)
				.IsRequired()
				.HasMaxLength(50);

			entity.Property(x => x.CourierCode)
				.IsRequired()
				.HasMaxLength(6);

			entity.Property(x => x.Price)
				.HasMaxLength(10);

			entity.Property(x => x.CreatedAt)
				.IsRequired();
		});

		modelBuilder.Entity<AwbTracking>(entity =>
		{
			entity.ToTable("AwbTrackings");
			entity.HasKey(x => x.Id);

			entity.Property(x => x.Status)
				.IsRequired()
				.HasMaxLength(50);

			entity.Property(x => x.Location)
				.HasMaxLength(200);

			entity.Property(x => x.CreatedDate)
				.IsRequired();

			entity.HasOne(x => x.Awb)
				.WithMany()
				.HasForeignKey(x => x.AwbId)
				.OnDelete(DeleteBehavior.Cascade);
		});

	}
}
