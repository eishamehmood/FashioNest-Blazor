using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Blazor.Model
{
    public class DapperRepository<TEntity> : IRepository<TEntity> where TEntity : class, new()
    {
        private readonly string connectionString;

        public DapperRepository()
        {
            this.connectionString ="Server=(localdb)\\mssqllocaldb;Database=FASHIONEST;Trusted_Connection=True;MultipleActiveResultSets=true";
            //this.connectionString = "Data Source=DockerTutorialDb;Initial Catalog=FASHIONEST;User ID=sa; Password=Dotnet@123;Encrypt=False;TrustServerCertificate=True;";

            //this.connectionString = "Server=FashioNestDB,1434;Database=FASHIONEST;User Id=sa;Password=Dotnet@123;MultipleActiveResultSets=true";


        }

    public void Add(TEntity entity)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var tableName = typeof(TEntity).Name;
                    var properties = typeof(TEntity).GetProperties();

                    var columnNames = string.Join(",", properties.Select(p => p.Name));
                    var parameterNames = string.Join(",", properties.Select(p => "@" + p.Name));

                    var query = $"INSERT INTO {tableName} ({columnNames}) VALUES ({parameterNames})";

                    connection.Execute(query, entity);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
            }


        }


        public bool EntityExists(string Id)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var tableName = typeof(TEntity).Name;
                    var query = $"SELECT COUNT(*) FROM {tableName} WHERE Id=@Id";

                    var count = connection.ExecuteScalar<int>(query, new { Id = Id });
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
                return false;
            }
        }


        public void Update(TEntity entity)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var tableName = typeof(TEntity).Name;
                    var properties = typeof(TEntity).GetProperties().Where(p => p.Name != "Id");

                    var setClause = string.Join(",", properties.Select(p => $"{p.Name}=@{p.Name}"));
                    var query = $"UPDATE {tableName} SET {setClause} WHERE Id=@Id";

                    connection.Execute(query, entity);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
            }
        }


        public List<TEntity> Get_All()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var tableName = typeof(TEntity).Name;
                    var query = $"SELECT * FROM {tableName}";

                    var entities = connection.Query<TEntity>(query).ToList();
                    return entities;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
                return new List<TEntity>();
            }
        }


        public TEntity GetBy_ID(string Id)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var tableName = typeof(TEntity).Name;
                    var query = $"SELECT * FROM {tableName} WHERE Id=@Id";

                    var entity = connection.QuerySingleOrDefault<TEntity>(query, new { Id = Id });
                    return entity;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
                return null;
            }
        }


        public void Delete(string Id)
        {
            try
            {
                if (!EntityExists(Id))
                {
                    Console.WriteLine("Error: Product does not exist.");
                    return;
                }

                using (var connection = new SqlConnection(connectionString))
                {
                    var tableName = typeof(TEntity).Name;
                    var query = $"DELETE FROM {tableName} WHERE Id=@Id";

                    connection.Execute(query, new { Id = Id });

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
            }
        }




    }
}
