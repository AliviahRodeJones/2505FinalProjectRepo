using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace PlantEmporium
{
    public class ProductsModel : PageModel
    {
    public List<Product> ProductsPage = new List<Product>{};

    [BindProperty]
    public string SelectedProductId { get; set; }
    // Stores the selected product id.

    public Product SelectedProduct { get; set; } 

    public int Quantity { get; set; } = 1;

    public List<Product> UserCart { get; set; }

    public List<Product> UserList { get; set; }

    public AppUser CurrentUser { get; set; } 
 

    public void OnGet()
    {
        ProductsPage = Product.GetProducts();

        string CurrentUserString = @HttpContext.Session.GetString("CurrentUserInformation");
        if (CurrentUserString == null)
        {
            RedirectToPage("/Index");
        } else
        {
        var options = new JsonSerializerOptions
        {
        PropertyNameCaseInsensitive = true
        };
    
        AppUser CurrentUser = JsonSerializer.Deserialize<AppUser>(CurrentUserString, options);
        //Deserializes the stored Json string.

        UserList = CurrentUser.SavedList;
        UserCart = CurrentUser.ShoppingCart;
        // Stores UserCart and UserList as stored SavedList and ShoppingCart items. 
        }
    }// end of getmethod

    public IActionResult OnPostSelect()
    {
        ProductsPage = Product.GetProducts();
        if (SelectedProductId != null)
            {
                SelectedProduct = Product.GetProductById(SelectedProductId);
            }
        return Page();
        //SelectedPlant = ProductsPage.FirstOrDefault(p => p.ProductId == product)
    
    }

    public IActionResult OnPostAddProductToCart()
    {
        //var ProductToAdd = Product.GetProductById(SelectedProduct)
        UserCart = CurrentUser.ShoppingCart;
        UserCart.Add(SelectedProduct);
    
        string userSavedJsonString = JsonSerializer.Serialize(CurrentUser);
        // Uses the Jsonserializer to convert the AppUser object containing the current users information to a string to be stored in Session State
        HttpContext.Session.SetString("CurrentUserInformation", userSavedJsonString);
        // Resets the Session state value to the updated User Information. 
    

        CurrentUser.SaveListToDatabase(CurrentUser);
        return Page(); 

    }

    public IActionResult AddProductToList()
    {
        //var ProductToAdd = Product.GetProductById(SelectedProduct)
        UserList = CurrentUser.SavedList;
        UserList.Add(SelectedProduct);
    
        string userSavedJsonString = JsonSerializer.Serialize(CurrentUser);
        // Uses the Jsonserializer to convert the AppUser object containing the current users information to a string to be stored in Session State
        HttpContext.Session.SetString("CurrentUserInformation", userSavedJsonString);
        // Resets the Session state value to the updated User Information. 
    

        CurrentUser.SaveListToDatabase(CurrentUser);

        return Page();
        }
    }

}