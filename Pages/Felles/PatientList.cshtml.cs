using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Felles
{
    public class PatientListModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public List<TestPatient> Patients { get; set; } = new();

        public void OnGet()
        {
            var query = TestData.Patients.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                var s = Search.Trim();
                query = query.Where(p => p.Fnr.Contains(s));
            }

            Patients = query.OrderBy(p => p.Name).ToList();
        }
    }
}