using Jewelry.DAL;
using System.Collections.Generic;

namespace Jewelry.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }

        public Product() { }

        public Product(int productId, string name, string description, decimal price, string imageUrl)
        {
            ProductId = productId;
            Name = name;
            Description = description;
            Price = price;
            ImageUrl = imageUrl;
        }

        // Get all products
        public static List<Product> GetAllProducts()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllProducts();
        }

        // Get a single product by ID
        public static Product GetProductById(int productId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetProductById(productId);
        }


        // Add new product
        public static int AddProduct(Product product)
        {
            DBservices dbs = new DBservices();
            return dbs.AddProduct(product);
        }

        // Update existing product
        public static int UpdateProduct(Product product)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdateProduct(product);
        }

        // Delete product by ID
        public static int DeleteProduct(int productId)
        {
            DBservices dbs = new DBservices();
            return dbs.DeleteProduct(productId);
        }

        // Get top 3 selling products
        public static List<Product> GetTop3Products()
        {
            DBservices dbs = new DBservices();
            return dbs.GetTop3Products();
        }
    }
}
