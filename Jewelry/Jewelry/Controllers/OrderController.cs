using Microsoft.AspNetCore.Mvc;
using Jewelry.Models;

namespace Jewelry.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        // POST: api/order
        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderRequest request)
        {
            try
            {
                int orderId = Order.Create(request.UserId);
                return Ok(orderId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // POST: api/order/item
        [HttpPost("item")]
        public IActionResult AddOrderItem([FromBody] OrderItemRequest request)
        {
            try
            {
                int result = OrderItem.Insert(request.OrderId, request.ProductId, request.Quantity);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("confirm")]
        public IActionResult ConfirmOrder([FromBody] int userId)
        {
            try
            {
                int orderId = Order.ConfirmAndClearCart(userId);
                return Ok(new { orderId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    // בקשת יצירת הזמנה
    public class OrderRequest
    {
        public int UserId { get; set; }
    }

    // בקשת הוספת מוצר להזמנה
    public class OrderItemRequest
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
