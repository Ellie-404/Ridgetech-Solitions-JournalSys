namespace JournalSys.Models;

public class Assignment
{
    public int Id { get; set; }
    public string Tittel { get; set; } = "";
    public string Oppgavetekst { get; set; } = "";
    public DateTime Opprettet { get; set; } = DateTime.Now;
    public int? PatientId { get; set; }
    public Patient? Patient { get; set; }
}