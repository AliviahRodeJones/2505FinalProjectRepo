using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Text.Json;


namespace PlantEmporium.Pages
{
   public class IndexModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public bool AuthenticatedPassword { get; set; }

    public void OnGet()
    {
        AuthenticatedPassword = false;
    }

    public IActionResult OnPost()
    {

        AppUser UserInformation = AppUser.PasswordByUsername(Username);
        if (UserInformation.UserPassword == Password)
            {
                string userSavedJsonString = JsonSerializer.Serialize(UserInformation);
                // Uses the Jsonserializer to convert the AppUser object containing the current users information to a string to be stored in Session State
                HttpContext.Session.SetString("CurrentUserInformation", userSavedJsonString);
                return RedirectToPage("/Products");
            } else
            {
                return RedirectToPage("/Index");
            }
    }
    } 
}




