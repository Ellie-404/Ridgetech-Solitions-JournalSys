using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// MIDLERTIDIG: testdata til frontend. Erstattes med database når backend er klar.
namespace JournalSys.Pages.Felles
{
    public class PatientListModel : PageModel
    {
        public List<TestPatient> Patients { get; set; } = new();

        public void OnGet()
        {
            Patients = TestData.Patients;
        }
    }
}