using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Felles
{
    // Alt innhold hentes med JavaScript fra API-et. PageModel sender bare id-en videre til siden.
    public class PatientProfileModel : PageModel
    {
        public int Id { get; set; }

        public void OnGet(int id)
        {
            Id = id;
        }
    }
}