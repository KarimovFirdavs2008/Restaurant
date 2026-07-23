using WebApplication2.DTOs;
using WebApplication2.Models;
using WebApplication2.Interfaces;
using AutoMapper;

namespace WebApplication2.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IMapper _mapper;
    private readonly IDeliveryRepository _repository;
    private readonly ILogger<DeliveryService> _logger;
    public DeliveryService(IMapper mapper, IDeliveryRepository repository, ILogger<DeliveryService> logger)
    {
        _mapper = mapper;
        _repository = repository;
        _logger = logger;
    }
    public Task<List<Delivery>> GetAllAsync()
    {
        _logger.LogInformation("Получение списка доставок");
        return _repository.GetAllAsync();
    }

    public Task<Delivery?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Получение доставок с Id = {Id}", id);
        return _repository.GetByIdAsync(id);
    }

    public async Task<Delivery> CreateAsync(DeliveryDto dto)
    {
        _logger.LogInformation("Создание доставок");
        var delivery = _mapper.Map<Delivery>(dto);
        return await _repository.CreateAsync(delivery);
    }

    public async Task<Delivery?> UpdateAsync(int id, DeliveryDto dto)
    {
        _logger.LogInformation("Обновление доставка с Id = {Id}", id);
        var delivery = await _repository.GetByIdAsync(id);
        if (delivery == null)
            return null;
        _mapper.Map(dto, delivery);
        return await _repository.UpdateAsync(id,delivery);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation(
            "Удаление доставка с Id = {Id}", id);
        return await _repository.DeleteAsync(id);
    }
}
