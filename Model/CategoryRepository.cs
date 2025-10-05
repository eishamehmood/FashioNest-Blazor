using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Blazor.Model
{
    public class CategoryRepository
    {


        private readonly string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";
        //private readonly string connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

        //private readonly string connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";

        public void Add(Category category)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Category (Id, Type) VALUES (@Id, @Type)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", category.Id);
                    command.Parameters.AddWithValue("@Type", category.Type);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Category> GetCategories()
        {
            List<Category> categoryList = new List<Category>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Type FROM Category";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Category category = new Category
                            {
                                Id = reader.GetString(reader.GetOrdinal("Id")),
                                Type = reader.GetString(reader.GetOrdinal("Type"))
                            };

                            categoryList.Add(category);
                        }
                    }
                }
            }

            return categoryList;
        }

        public void Delete(string Id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Category WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", Id);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Category category)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Category SET Type = @Type WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", category.Id);
                    command.Parameters.AddWithValue("@Type", category.Type);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}



