namespace JournalSys.Models;

public class User
{
    public int Id { get; set; }
    public string Brukernavn { get; set; } = "";
    public string PassordHash { get; set; } = "";
    public string Rolle { get; set; } = "Sekretaer";
    public string Fornavn { get; set; } = "";
    public string Etternavn { get; set; } = "";
    public string Epost { get; set; } = "";
    public bool Aktiv { get; set; } = true;
}