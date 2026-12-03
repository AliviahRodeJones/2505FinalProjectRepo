using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
namespace PlantEmporium;
public class Product
{
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public Double Price { get; set; }

    public string Details { get; set; }

    public string ImageString { get; set; }

    public string Type { get; set; }
    

    
    public static List<Product> GetProducts(){
            List<Product> ProductsList = new List<Product>{};
            string connectionString = "Data Source=PlantEmporium.db";

            using(SqliteConnection connection = new SqliteConnection(connectionString))
            {
            connection.Open(); 
            // opens the connection

            string sql = "SELECT ProductId, ProductName, Details, Price, ImageFileName, ProductType FROM Products WHERE ProductType = 'Plant'";
            // SQL statement to return all values from the Products table

            // Executes the SQL statement against the database. 
            using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                //Creates a reader object
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductsList.Add(new Product
                        {
                            // Populates new product
                            ProductId = reader.GetString(0),
                            ProductName = reader.GetString(1),
                            Price = reader.GetDouble(3),
                            Details = reader.GetString(2),
                            ImageString = reader.GetString(4),
                            Type = reader.GetString(5)
                        });
                        // Adds the columns
                    }
                    // Loops through the result set. 
                }
            }

        }
        return ProductsList;
    }


    public static Product? GetProductById(string ProductId)
    {
        var connection = DatabaseMethods.OpenConnection();

        connection.Open(); 
        // opens the connection
        string sql = "SELECT * FROM Products WHERE ProductId = @Id";

        using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", ProductId);
                //Creates a reader object
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product
                        {
                            ProductId = reader.GetString(0),
                            ProductName = reader.GetString(1),
                            Price = reader.GetDouble(2),
                            Details = reader.GetString(3),
                            ImageString = reader.GetString(4),
                            Type = reader.GetString(5)
                        };
                    }

                }
                return null;
            }
        }
}

public class Plant : Product
{
    //public string Recommendation { get; set; }
    public static List<Product> GetRecommendations(string ProductId)
    {
        List<Product> RecommendedProductsList = new List<Product>();

        var connection = DatabaseMethods.OpenConnection();

        connection.Open(); 
        // opens the connection
        string sql = "SELECT RecommendedProducts.RecommendedProductId, Products.ProductName FROM RecommendedProducts INNER JOIN Products ON RecommendedProducts.RecommendedProductId = Products.ProductId WHERE OriginalProductId = @Id";

        using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", ProductId);
                //Creates a reader object
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        RecommendedProductsList.Add(new Product
                        {
                            ProductId = reader.GetString(0),
                            ProductName = reader.GetString(1)
                        });
                    }

                }
                //return RecommendedProductsList;
            }



        // Write code to query the database for recommended products based on a products productId.

        return RecommendedProductsList;
    }

    //public static List<Product>;
}

// public class Supply : Product
// {
    
// }
