using System;
using System.Data.SqlClient;


namespace Blazor.Model
{
    public class OrderRepository
    {


        public void AddOrder(Order order)
        {
            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";
            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Updated SQL Query to include 'bill' and 'userId'
                string query = @"
            INSERT INTO [Order] 
            (Email, Country, FirstName, LastName, Address, City, Zip, PhoneNumber, PaymentMethod, 
            CardName, CardNumber, CreatedDate, bill, userId) 
            VALUES 
            (@Email, @Country, @FirstName, @LastName, @Address, @City, @Zip, @PhoneNumber, @PaymentMethod, 
            @CardName, @CardNumber, @CreatedDate, @bill, @userId)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Ensure the CreatedDate is set to the current UTC time if not already set
                    order.CreatedDate = DateTime.UtcNow;

                    // Add parameters for each field
                    command.Parameters.AddWithValue("@Email", order.Email);
                    command.Parameters.AddWithValue("@Country", order.Country);
                    command.Parameters.AddWithValue("@FirstName", order.FirstName);
                    command.Parameters.AddWithValue("@LastName", order.LastName);
                    command.Parameters.AddWithValue("@Address", order.Address);
                    command.Parameters.AddWithValue("@City", order.City);
                    command.Parameters.AddWithValue("@Zip", order.Zip);
                    command.Parameters.AddWithValue("@PhoneNumber", order.PhoneNumber);
                    command.Parameters.AddWithValue("@PaymentMethod", order.PaymentMethod);

                    // Handle nullable card details
                    command.Parameters.AddWithValue("@CardName", (object)order.CardName ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CardNumber", (object)order.CardNumber ?? DBNull.Value);
                    
                    // Add the bill and userId parameters
                    command.Parameters.AddWithValue("@bill", order.bill);  // Assuming `bill` is a decimal in the Order class
                    command.Parameters.AddWithValue("@userId", (object)order.userId ?? DBNull.Value);  // Handle null userId

                    // Add CreatedDate parameter
                    command.Parameters.AddWithValue("@CreatedDate", order.CreatedDate);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }



        //method to add orderDescription
        public void AddOrderDescription(OrderDescription orderDescription)
        {
            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";
            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                INSERT INTO OrderDescription
                (orderId, productId)
                VALUES 
                (@orderId, @productId)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Map parameters to the OrderDescription class properties
                    command.Parameters.AddWithValue("@orderId", orderDescription.orderId);
                    command.Parameters.AddWithValue("@productId", orderDescription.productId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }




        //fucntion to get all the order from the database
        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();
            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";


            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";
            // string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT Id, Email, Country, FirstName, LastName, Address, City, Zip, PhoneNumber, PaymentMethod, 
                   CardName, CardNumber, CreatedDate, bill, userId
            FROM [Order]";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order order = new Order();
                            order.Id = Convert.ToInt32(reader["Id"]);
                            order.Email = reader["Email"].ToString();
                            order.Country = reader["Country"].ToString();
                            order.FirstName = reader["FirstName"].ToString();
                            order.LastName = reader["LastName"].ToString();
                            order.Address = reader["Address"].ToString();
                            order.City = reader["City"].ToString();
                            order.Zip = reader["Zip"].ToString();
                            order.PhoneNumber = reader["PhoneNumber"].ToString();
                            order.PaymentMethod = reader["PaymentMethod"].ToString();
                            order.CardName = reader["CardName"].ToString();
                            order.CardNumber = reader["CardNumber"].ToString();
                            order.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);

                            // Handle nullable 'bill' (decimal type)
                            order.bill = reader["bill"] != DBNull.Value ? Convert.ToDecimal(reader["bill"]) : 0;

                            // Handle nullable 'userId' (string type)
                            order.userId = reader["userId"] != DBNull.Value ? reader["userId"].ToString() : null;

                            orders.Add(order);
                        }
                    }
                }
            }

            return orders;
        }


        public int GetLastOrderId()
        {

            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 Id FROM [Order] ORDER BY Id DESC"; // Query to get the last inserted orderId

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar()); // Returns the last orderId
                }
            }
        }







        public string GetUserIdByEmail(string email)
        {

            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            // string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";
            string userId = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Query to fetch the userId based on email
                string query = @"
                SELECT Id 
                FROM AspNetUsers 
                WHERE Email = @Email";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add the email parameter to prevent SQL injection
                    command.Parameters.AddWithValue("@Email", email);

                    connection.Open();

                    // Execute the query and retrieve the userId
                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        userId = result.ToString();
                    }
                }
            }

            return userId;  // Will return null if no user found, otherwise the userId
        }

    }

}
