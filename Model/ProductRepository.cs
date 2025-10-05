using Microsoft.Data.SqlClient;
using System.Collections;


namespace Blazor.Model
{ 
    public class ProductRepository
    {
        public void Add(Product product)
        {
            string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";


            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";
            //string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                INSERT INTO Product 
                (Id, Name, Type, Price, Quantity, ImageUrl, Description, Color, FabricMaterial) 
                VALUES 
                (@Id, @Name, @Type, @Price, @Quantity, @ImageUrl, @Description, @Color, @FabricMaterial)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters for all columns
                    command.Parameters.AddWithValue("@Id", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Type", product.Type);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    command.Parameters.AddWithValue("@ImageUrl", string.IsNullOrEmpty(product.ImageUrl) ? DBNull.Value : (object)product.ImageUrl);
                    command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(product.Description) ? DBNull.Value : (object)product.Description);
                    command.Parameters.AddWithValue("@Color", string.IsNullOrEmpty(product.Color) ? DBNull.Value : (object)product.Color);
                    command.Parameters.AddWithValue("@FabricMaterial", string.IsNullOrEmpty(product.FabricMaterial) ? DBNull.Value : (object)product.FabricMaterial);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        public void UpdateProductQuantity(string productId, int quantity)
        {
            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";


            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            UPDATE Product 
            SET Quantity = Quantity - @Quantity 
            WHERE Id = @ProductId AND Quantity >= @Quantity";  // Ensure we don't go below 0

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters to prevent SQL injection
                    command.Parameters.AddWithValue("@Quantity", quantity);
                    command.Parameters.AddWithValue("@ProductId", productId);

                    connection.Open();

                    // Execute the query and get the number of affected rows
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        // Handle the case where no rows were affected, i.e., quantity is insufficient
                        throw new InvalidOperationException("Not enough stock available to subtract the specified quantity.");
                    }
                }
            }
        }



        public List<Product> GetProduct()
        {
            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";


            List<Product> productList = new List<Product>();

            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Updated query to select all the necessary columns
                string query = @"
                SELECT Id, Name, Type, Price, Quantity, ImageUrl, Description, Color, FabricMaterial 
                FROM Product";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                Id = reader.GetString(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Type = reader.GetString(reader.GetOrdinal("Type")),
                                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                Color = reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                                FabricMaterial = reader.IsDBNull(reader.GetOrdinal("FabricMaterial")) ? null : reader.GetString(reader.GetOrdinal("FabricMaterial"))
                            };

                            productList.Add(product);
                        }
                    }
                }
            }

            return productList;
        }


        public void Delete(string Id)
        {

            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Product WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", Id);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Product product)
        {
            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                UPDATE Product 
                SET 
                    Name = @Name,
                    Type = @Type, 
                    Price = @Price, 
                    Quantity = @Quantity, 
                    ImageUrl = @ImageUrl, 
                    Description = @Description, 
                    Color = @Color, 
                    FabricMaterial = @FabricMaterial 
                WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters for all columns
                    command.Parameters.AddWithValue("@Id", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Type", product.Type);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    command.Parameters.AddWithValue("@ImageUrl", string.IsNullOrEmpty(product.ImageUrl) ? DBNull.Value : (object)product.ImageUrl);
                    command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(product.Description) ? DBNull.Value : (object)product.Description);
                    command.Parameters.AddWithValue("@Color", string.IsNullOrEmpty(product.Color) ? DBNull.Value : (object)product.Color);
                    command.Parameters.AddWithValue("@FabricMaterial", string.IsNullOrEmpty(product.FabricMaterial) ? DBNull.Value : (object)product.FabricMaterial);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }






        //public List<Product> Search(string keyword)
        //{
        //    string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

        //    List<Product> productList = new List<Product>();

        //    // Split the input keyword by spaces into an array
        //    string[] keywords = keyword.Split(' ');

        //    // Base query
        //    string baseQuery = @"
        //    SELECT Id, Name, Type, Price, Quantity, ImageUrl, Description, Color, FabricMaterial 
        //    FROM Product
        //    WHERE (";

        //    // Dynamically build conditions for each keyword
        //    List<string> conditions = new List<string>();
        //    for (int i = 0; i < keywords.Length; i++)
        //    {
        //        conditions.Add($@"
        //    LOWER(Name) LIKE @Keyword{i} OR
        //    LOWER(Type) LIKE @Keyword{i} OR
        //    LOWER(Id) LIKE @Keyword{i} OR
        //    LOWER(FabricMaterial) LIKE @Keyword{i} OR
        //    LOWER(Color) LIKE @Keyword{i} OR
        //    LOWER(Description) LIKE @Keyword{i}");
        //    }

        //    // Join all conditions using "OR" and close the WHERE clause
        //    string finalQuery = baseQuery + string.Join(" OR ", conditions) + ")";

        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(finalQuery, connection))
        //        {
        //            // Add parameters for each keyword
        //            for (int i = 0; i < keywords.Length; i++)
        //            {
        //                command.Parameters.AddWithValue($"@Keyword{i}", "%" + keywords[i].ToLower() + "%");
        //            }

        //            connection.Open();

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    Product product = new Product
        //                    {
        //                        Id = reader.GetString(reader.GetOrdinal("Id")),
        //                        Name = reader.GetString(reader.GetOrdinal("Name")),
        //                        Type = reader.GetString(reader.GetOrdinal("Type")),
        //                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
        //                        Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
        //                        ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
        //                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
        //                        Color = reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
        //                        FabricMaterial = reader.IsDBNull(reader.GetOrdinal("FabricMaterial")) ? null : reader.GetString(reader.GetOrdinal("FabricMaterial"))
        //                    };

        //                    productList.Add(product);
        //                }
        //            }
        //        }
        //    }

        //    return productList;
        //}



        public  List<Product> Search(string keyword)
        {

            //string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

            //string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";


            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";

            List<Product> productList = new List<Product>();

            // Split the input keyword by spaces into an array
            string[] keywords = keyword.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Base query
            string baseQuery = @"
            SELECT Id, Name, Type, Price, Quantity, ImageUrl, Description, Color, FabricMaterial 
            FROM Product
            WHERE (";

            // Dynamically build conditions for each keyword to match complete words
            List<string> conditions = new List<string>();
            for (int i = 0; i < keywords.Length; i++)
            {
                conditions.Add($@"
                LOWER(Name) = @Keyword{i} OR
                LOWER(Type) = @Keyword{i} OR
                LOWER(Id) = @Keyword{i} OR
                LOWER(FabricMaterial) = @Keyword{i} OR
                LOWER(Color) = @Keyword{i} OR
                LOWER(Description) = @Keyword{i}");
            }

            // Join all conditions using "OR" and close the WHERE clause
            string finalQuery = baseQuery + string.Join(" OR ", conditions) + ")";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(finalQuery, connection))
                {
                    // Add parameters for each keyword
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        command.Parameters.AddWithValue($"@Keyword{i}", keywords[i].ToLower());
                    }

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                Id = reader.GetString(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Type = reader.GetString(reader.GetOrdinal("Type")),
                                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ImageUrl")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                Color = reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                                FabricMaterial = reader.IsDBNull(reader.GetOrdinal("FabricMaterial")) ? null : reader.GetString(reader.GetOrdinal("FabricMaterial"))
                            };

                            productList.Add(product);
                        }
                    }
                }
            }

            return productList;
        }

    }


}

