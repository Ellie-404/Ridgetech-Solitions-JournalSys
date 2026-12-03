using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// MIDLERTIDIG: testdata til frontend. Erstattes med database når backend er klar.

namespace JournalSys.Pages.Felles
{
    public class PatientProfileModel : PageModel
    {
        public TestPatient? Patient { get; set; }

        public IActionResult OnGet(int id)
        {
            Patient = TestData.Patients.FirstOrDefault(p => p.Id == id);
            return Page();
        }
    }
}
