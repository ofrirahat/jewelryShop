using Jewelry.DAL;

namespace Jewelry.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public OrderItem() { }

        public OrderItem(int orderItemId, int orderId, int productId, int quantity)
        {
            OrderItemId = orderItemId;
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
        }

        public static int Insert(int orderId, int productId, int quantity)
        {
            DBservices dbs = new DBservices();
            return dbs.InsertOrderItem(orderId, productId, quantity);
        }
    }
}
