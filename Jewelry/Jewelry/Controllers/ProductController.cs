using Microsoft.AspNetCore.Mvc;
using Jewelry.Models;
using System.Collections.Generic;

namespace Jewelry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        // GET: api/Product
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            List<Product> products = Product.GetAllProducts();
            return Ok(products);
        }

        // GET: api/Product/5
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            Product product = Product.GetProductById(id);
            if (product != null)
                return Ok(product);
            else
                return NotFound(new { message = "Product not found" });
        }

        // POST: api/Product
        [HttpPost]
        public IActionResult Add([FromBody] Product product)
        {
            int result = Product.AddProduct(product);
            return Ok(new { message = "Product added", result });
        }

        // PUT: api/Product/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Product product)
        {
            product.ProductId = id;
            int result = Product.UpdateProduct(product);
            return Ok(new { message = "Product updated", result });
        }

        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int result = Product.DeleteProduct(id);
            return Ok(new { message = "Product deleted", result });
        }

        // GET: api/Product/top3
        [HttpGet("top3")]
        public ActionResult<IEnumerable<Product>> GetTop3()
        {
            List<Product> topProducts = Product.GetTop3Products();
            return Ok(topProducts);
        }
    }
}
