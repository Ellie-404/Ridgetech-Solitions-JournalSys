using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JournalSys.Pages.Felles
{
    public class TestsModel : PageModel
    {
        public record ProveType(string Navn, string Kategori);

        public List<ProveType> ProveTyper { get; } = new()
        {
            new("Hemoglobin (Hb)", "Blodprøver"),
            new("CRP", "Blodprøver"),
            new("Blodsukker", "Blodprøver"),
            new("HbA1c", "Blodprøver"),
            new("Kolesterol", "Blodprøver"),
            new("Senkningsreaksjon (SR)", "Blodprøver"),

            new("Urinstix", "Urinprøver"),
            new("Urinkultur", "Urinprøver"),
            new("Graviditetstest", "Urinprøver"),

            new("Røntgen", "Bildediagnostikk"),
            new("Ultralyd", "Bildediagnostikk"),
            new("CT", "Bildediagnostikk"),
            new("MR", "Bildediagnostikk"),

            new("Strep A-test (hals)", "Mikrobiologi"),
            new("Avføringsprøve", "Mikrobiologi"),
            new("Covid-test", "Mikrobiologi"),

            new("EKG", "Funksjonsprøver"),
            new("Spirometri", "Funksjonsprøver"),
            new("Hørselstest", "Funksjonsprøver"),
        };
        public void OnGet()
        {
            
        }
    }
}
