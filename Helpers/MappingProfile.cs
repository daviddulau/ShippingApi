using AutoMapper;
using ShippingApi.Services.Dhl.Dto;
using ShippingApi.Services.Generics.Dtos;

namespace ShippingApi.Helpers;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		//Requests
		CreateMap<RateRequest, DhlRateRequest>();

		CreateMap<CreateShipmentRequest, DhlCreateShipmentRequest>();
		CreateMap<PickupRequest, DhlPickupRequest>();
		CreateMap<AutoShippingRequest, DhlAutoShippingRequest>();

		//Responses
		CreateMap<DhlRateResponse, RateResponse>()
			.ForMember(d => d.Products, opt => opt.MapFrom(s => s.Products))
			.ForMember(d => d.ExchangeRates, opt => opt.MapFrom(s => s.ExchangeRates))
			.ForMember(d => d.Warnings, opt => opt.MapFrom(s => s.Warnings));

		CreateMap<DhlCreateShipmentResponse, CreateShipmentResponse>();
		CreateMap<DhlPickupResponse, PickupResponse>();
		CreateMap<DhlShipmentResult, ShipmentResult>();
	}
}
