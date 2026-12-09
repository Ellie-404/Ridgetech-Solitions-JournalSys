using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Felles
{
    // Pasientene hentes med JavaScript fra GET /patients, så PageModel trenger ikke gjøre noe.
    public class PatientListModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}