using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Felles
{
    public class NewPatientFormModel : PageModel
    {
        [BindProperty]
        public TestPatient NewPatient { get; set; } = new() { BirthDate = DateTime.Today };

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!Regex.IsMatch(NewPatient.Fnr ?? "", @"^\d{11}$"))
                ModelState.AddModelError("NewPatient.Fnr", "Fødselsnummer må være 11 siffer.");
            else if (TestData.Patients.Any(p => p.Fnr == NewPatient.Fnr))
                ModelState.AddModelError("NewPatient.Fnr", "Fødselsnummeret finnes allerede.");

            if (!ModelState.IsValid) return Page();

            TestData.Add(NewPatient);
            return RedirectToPage("/Felles/PatientList");
        }
    }
}