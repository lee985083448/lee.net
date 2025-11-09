using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Create(Order order)
    {
        var createdOrder = await _orderService.AddOrderAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = createdOrder.Id }, createdOrder);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult>
    UpdateStatus(int id, [FromBody] string status)
    {
        var success = await _orderService.UpdateOrderStatusAsync(id, status);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("merchant/{merchantId}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetByMerchantId(int merchantId)
    {
        var orders = await _orderService.GetOrdersByMerchantIdAsync(merchantId);
        return Ok(orders);
    }

    [HttpGet("today")]
    public async Task<ActionResult<IEnumerable<Order>>> GetTodayOrders()
    {
        var orders = await _orderService.GetTodayOrdersAsync();
        return Ok(orders);
    }
}