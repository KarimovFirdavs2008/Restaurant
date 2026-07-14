using WebApplication2.DTOs;
using WebApplication2.Models;
using WebApplication2.Interfaces;
using AutoMapper;

namespace WebApplication2.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IMapper _mapper;
    private readonly IDeliveryRepository _repository;

    public DeliveryService(IMapper mapper, IDeliveryRepository repository)
    {
        _mapper = mapper;
        _repository = repository;
    }
    public Task<List<Delivery>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<Delivery?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<Delivery> CreateAsync(DeliveryDto dto)
    {
        var delivery = _mapper.Map<Delivery>(dto);
        return await _repository.CreateAsync(delivery);
    }

    public async Task<Delivery?> UpdateAsync(int id, DeliveryDto dto)
    {
        var delivery = await _repository.GetByIdAsync(id);
        if (delivery == null)
            return null;
        _mapper.Map(dto, delivery);
        return await _repository.UpdateAsync(id,delivery);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
