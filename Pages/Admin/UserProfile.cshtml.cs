using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Admin
{
    // Data hentes med JavaScript (fetch), så PageModel trenger ikke gjøre noe.
    public class UserProfileModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}