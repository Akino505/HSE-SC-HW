using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.Api.DTO;
using Orders.Api.Domain.Entities;
using Orders.Api.Infrastructure.Persistence;
using Orders.Api.Infrastructure.Outbox;
using Shared.Contracts.Events;
using System.Text.Json;

namespace Orders.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly OrdersDbContext _db;
        public OrdersController(OrdersDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderRequest request)
        {
            if (request.UserId <= 0 || request.Amount <= 0)
            {
                return BadRequest("Invalid user ID or amount.");
            }

            await using var transaction = await _db.Database.BeginTransactionAsync();
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Amount = request.Amount,
                Status = OrderStatus.Pending
            };

            var orderEvent = new OrderCreatedEvent
            {
                MessageId = Guid.NewGuid(),
                OrderId = order.Id,
                UserId = order.UserId,
                Amount = order.Amount
            };

            _db.Orders.Add(order);
            _db.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                MessageId = orderEvent.MessageId,
                MessageType = nameof(OrderCreatedEvent),
                Payload = JsonSerializer.Serialize(orderEvent)
            });
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return CreatedAtAction(
                nameof(GetOrder),
                new { id = order.Id },
                new OrderResponse
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    Amount = order.Amount,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt
                });
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders(
            [FromQuery] long userId)
        {
            var orders = await _db.Orders
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new OrderResponse
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Amount = x.Amount,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                }).ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var order = await _db.Orders.FirstOrDefaultAsync(x => x.Id == id);
            if (order == null)
                return NotFound("Order not found.");
            return Ok(new OrderResponse
            {
                Id = order.Id,
                UserId = order.UserId,
                Amount = order.Amount,
                Status = order.Status,
                CreatedAt = order.CreatedAt
            });
        }
    }
}
