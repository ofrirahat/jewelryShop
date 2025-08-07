using System.Data;
using Jewelry.Models;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Jewelry.DAL
{
    public class DBservices
    {

        public SqlDataAdapter da;
        public DataTable dt;

        public DBservices()
        {
        }
        public SqlConnection connect(String conString)
        {

            // read the connection string from the configuration file
            IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json").Build();
            string cStr = configuration.GetConnectionString("myProjDB");
            SqlConnection con = new SqlConnection(cStr);
            con.Open();
            return con;
        }

        public User RegisterUser(User user)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("RegisterUser", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@IsAdmin", user.IsAdmin);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = (int)reader["UserId"],
                    FullName = reader["FullName"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = "", // לא נחזיר את הסיסמה
                    IsAdmin = (bool)reader["IsAdmin"]
                };
            }

            return null;
        }


        public User LoginUser(string email, string password)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
                cmd = new SqlCommand("LoginUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password); 

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    User u = new User
                    {
                        UserId = (int)reader["UserId"],
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString(),
                        IsAdmin = (bool)reader["IsAdmin"]
                    };

                    return u;
                }
                else
                {
                    return null;
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("GetAllProducts", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductId = (int)reader["ProductId"],
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"]),
                    ImageUrl = reader["ImageUrl"].ToString()
                });
            }

            return products;
        }

        public Product GetProductById(int productId)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("GetProductById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", productId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    ProductId = (int)reader["ProductId"],
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"]),
                    ImageUrl = reader["ImageUrl"].ToString()
                };
            }

            return null;
        }


        public int AddProduct(Product product)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("AddProduct", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Description", product.Description);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@ImageUrl", product.ImageUrl);

            return cmd.ExecuteNonQuery();
        }

        public int UpdateProduct(Product product)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("UpdateProduct", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Description", product.Description);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@ImageUrl", product.ImageUrl);

            return cmd.ExecuteNonQuery();
        }

        public int DeleteProduct(int productId)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("DeleteProduct", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductId", productId);
            return cmd.ExecuteNonQuery();
        }

        // ---------------------- Orders ----------------------

        public int CreateOrder(int userId)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("CreateOrder", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", userId);
            object result = cmd.ExecuteScalar();
            return Convert.ToInt32(result); // מחזיר את OrderId החדש
        }

        public int InsertOrderItem(int orderId, int productId, int quantity)
        {
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("InsertOrderItem", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@OrderId", orderId);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);

            return cmd.ExecuteNonQuery();
        }

        // ---------------------- Top 3 Products ----------------------

        public List<Product> GetTop3Products()
        {
            List<Product> topProducts = new List<Product>();
            using SqlConnection con = connect("myProjDB");
            using SqlCommand cmd = new SqlCommand("GetTop3Products", con);
            cmd.CommandType = CommandType.StoredProcedure;

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                topProducts.Add(new Product
                {
                    ProductId = (int)reader["ProductId"],
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"]),
                    ImageUrl = reader["ImageUrl"].ToString()
                });
            }
            return topProducts;
        }

        public List<CartItem> GetCartByUser(int userId)
        {
            SqlConnection con = connect("myProjDB");
            SqlCommand cmd = new SqlCommand("GetCartByUser", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId);

            SqlDataReader reader = cmd.ExecuteReader();
            List<CartItem> cart = new List<CartItem>();

            while (reader.Read())
            {
                cart.Add(new CartItem
                {
                    ProductId = (int)reader["ProductId"],
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Price = (decimal)reader["Price"],
                    ImageUrl = reader["ImageUrl"].ToString(),
                    Quantity = (int)reader["Quantity"]
                });
            }
            return cart;
        }

        public void AddToCart(int userId, int productId, int quantity)
        {
            SqlConnection con = connect("myProjDB");
            SqlCommand cmd = new SqlCommand("AddToCart", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.ExecuteNonQuery();
        }

        public void RemoveFromCart(int userId, int productId)
        {
            SqlConnection con = connect("myProjDB");
            SqlCommand cmd = new SqlCommand("RemoveFromCart", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.ExecuteNonQuery();
        }

        public void UpdateCartQuantity(int userId, int productId, int quantity)
        {
            SqlConnection con = connect("myProjDB");
            SqlCommand cmd = new SqlCommand("UpdateCartQuantity", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.ExecuteNonQuery();
        }

        public int ConfirmOrderAndClearCart(int userId)
        {
            SqlConnection con = connect("myProjDB");
            SqlCommand cmd = new SqlCommand("SP_ConfirmOrderAndClearCart", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", userId);

            int orderId = -1;

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    orderId = Convert.ToInt32(reader["OrderId"]);
                }
            }

            return orderId;
        }



    }
}
