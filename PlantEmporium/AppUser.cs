using Microsoft.Data.Sqlite;
using System.Linq;
using System.Collections.Generic;
using SQLitePCL;

namespace PlantEmporium;

public class AppUser
{
    
    public int? UserId { get; set; }

    public string? UserName { get; set; }
    
    public string? UserPassword { get; set; }

    public List<Product>? ShoppingCart { get; set;}

    public List<Product>? SavedList { get; set;}

    public static List<AppUser> LoadUserList()
    {
        List<AppUser> UserList = new List<AppUser>();
        
        using (var connection = new SqliteConnection("Data Source=PlantEmporium.db"))
        {
            connection.Open();
            string sql = "SELECT UserId, Username, UserPassword FROM Users";
            using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                //Creates a reader object
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        UserList.Add(new AppUser
                        {
                        // Populates new user
                        UserId = reader.GetInt16(0),
                        UserName = reader.GetString(1),
                        UserPassword = reader.GetString(2)
                        });
                        // Adds the columns
                    } // reader end
                } // execute reader end
            } // sqlite command connection end
        }// db connection end
        return UserList;
    } //loaduserlist end

    public static AppUser PasswordByUsername(string Username)
    {
        bool CorrectPassword = false;
        List<AppUser> UserList = LoadUserList();

        var correctPasswordList = from u in UserList
                                where u.UserName == Username
                                select u;
        
        var correctUserIdList = from u in UserList
        where u.UserName == Username
        select u.UserId;

        AppUser? correctPassword = correctPasswordList.FirstOrDefault();
        return correctPassword;
    }


    public void SaveListToDatabase(AppUser UpdatedUserProfile)
    {
        var connection = DatabaseMethods.OpenConnection();

        string sql = "UPDATE Users SET ShoppingCart = @ShoppingCart, SavedList = @SavedList WHERE UserId = UpdatedUserProfile.UserId";
        //UpdatedUserProfile.ShoppingCart|UpdatedUserProfile.SavedList
        using (SqliteCommand command = new SqliteCommand(sql, connection))
        {
            command.Parameters.AddWithValue("@ShoppingCart", UpdatedUserProfile.ShoppingCart);
            command.Parameters.AddWithValue("@SavedList", UpdatedUserProfile.SavedList);
        }
    } 
}
