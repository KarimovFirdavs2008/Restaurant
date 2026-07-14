using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.DTOs;
using WebApplication2.Services;

namespace WebApplication2.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DeliveryController : ControllerBase
{
    private readonly IDeliveryService _deliveryService;
    public DeliveryController(IDeliveryService deliveryService)
    {
        _deliveryService = deliveryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDeliveriesAll()
    {
        return Ok(await _deliveryService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDeliveryById(int id)
    {
        return Ok(await _deliveryService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> CreateDelivery(DeliveryDto dto)
    {
        var delivery = await _deliveryService.CreateAsync(dto);
        return Ok(delivery);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDelivery(int id, DeliveryDto dto)
    {
        var delivery = await _deliveryService.UpdateAsync(id, dto);
        return Ok(delivery);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDelivery(int id)
    {
        var delivery = await _deliveryService.DeleteAsync(id);
        return Ok(delivery);
    }
}