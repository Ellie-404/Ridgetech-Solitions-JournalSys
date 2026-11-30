using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Felles
{
    public class TimetableModel : PageModel
    {
        public List<DateTime> Tidspunkt { get; set; } = new();
        public List<DateTime> Booket { get; set; } = new();

        public void OnGet()
        {
            var dag = DateTime.Today;

            for (var t = dag.AddHours(8); t < dag.AddHours(16); t = t.AddMinutes(30))
            {
                Tidspunkt.Add(t);
            }

            Booket.Add(dag.AddHours(9));
            Booket.Add(dag.AddHours(10).AddMinutes(30));
        }
    }
}