using System.Data;
using Microsoft.Data.Sqlite;

public class DatabaseMethods
{

    public static SqliteConnection OpenConnection()
    {
        string connectionString = "Data Source=PlantEmporium.db";

        var connection = new SqliteConnection(connectionString);

        return connection;
        }
    }

    

    
   