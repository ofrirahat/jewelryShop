using Jewelry.DAL;

namespace Jewelry.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }

        public Order() { }

        public Order(int orderId, int userId, DateTime orderDate)
        {
            OrderId = orderId;
            UserId = userId;
            OrderDate = orderDate;
        }

        public static int Create(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.CreateOrder(userId);
        }

        public static int ConfirmAndClearCart(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.ConfirmOrderAndClearCart(userId);
        }
    }
}
