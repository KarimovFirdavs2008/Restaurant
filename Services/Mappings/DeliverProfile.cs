using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.DTOs;
using WebApplication2.Models;

namespace WebApplication2.Services.Mappings;

public class DeliverProfile : Profile
{
    public DeliverProfile()
    {
        CreateMap<DeliveryDto, Delivery>();
    }
}