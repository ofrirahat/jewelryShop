using Microsoft.AspNetCore.Mvc;
using Jewelry.Models;

namespace Jewelry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        // שליפת תוכן הסל לפי מזהה משתמש
        [HttpGet("{userId}")]
        public ActionResult<List<CartItem>> GetCart(int userId)
        {
            try
            {
                var cartItems = CartItem.GetCartByUser(userId);
                return Ok(cartItems);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // הוספת מוצר לסל
        [HttpPost("add")]
        public IActionResult AddToCart([FromBody] CartRequest request)
        {
            try
            {
                CartItem.AddToCart(request.UserId, request.ProductId, request.Quantity);
                return Ok(new { message = "Item added to cart" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // עדכון כמות מוצר בסל
        [HttpPut("update")]
        public IActionResult UpdateQuantity([FromBody] CartRequest request)
        {
            try
            {
                CartItem.UpdateCartQuantity(request.UserId, request.ProductId, request.Quantity);
                return Ok(new { message = "Cart item updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // הסרה של מוצר מהסל
        [HttpDelete("{userId}/{productId}")]
        public IActionResult RemoveItem(int userId, int productId)
        {
            try
            {
                CartItem.RemoveFromCart(userId, productId);
                return Ok(new { message = "Item removed from cart" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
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

    public class CartRequest
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
