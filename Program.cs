using Microsoft.EntityFrameworkCore;
using ShippingApi.Domain;
using ShippingApi.Helpers;
using ShippingApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ShippingDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();

builder.Services.AddMappings();
builder.Services.AddCouriers(builder.Configuration);
builder.Services.AddScoped<IAwbRepository, AwbRepository>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
	db.Database.Migrate();
}

app.Run();
public partial class Program { }