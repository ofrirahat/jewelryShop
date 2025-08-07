using Jewelry.DAL;
using System.Collections.Generic;

namespace Jewelry.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }         
        public string Description { get; set; }  
        public decimal Price { get; set; }       
        public string ImageUrl { get; set; }   
        public int Quantity { get; set; }


        public static List<CartItem> GetCartByUser(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetCartByUser(userId);
        }

        public static void AddToCart(int userId, int productId, int quantity)
        {
            DBservices dbs = new DBservices();
            dbs.AddToCart(userId, productId, quantity);
        }

        public static void RemoveFromCart(int userId, int productId)
        {
            DBservices dbs = new DBservices();
            dbs.RemoveFromCart(userId, productId);
        }

        public static void UpdateCartQuantity(int userId, int productId, int quantity)
        {
            DBservices dbs = new DBservices();
            dbs.UpdateCartQuantity(userId, productId, quantity);
        }

        public static int ConfirmOrder(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.ConfirmOrderAndClearCart(userId);
        }

    }
}
