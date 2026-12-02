using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// MIDLERTIDIG: testdata til frontend. Erstattes med database når backend er klar.

namespace JournalSys.Pages.Felles
{
    public class PatientProfileModel : PageModel
    {
        public TestPatient Patient { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            var patient = TestData.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null) return NotFound();

            Patient = patient;
            return Page();
        }
    }
}
