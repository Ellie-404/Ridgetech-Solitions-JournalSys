namespace JournalSys.Models;

public class Submission
{
    public int Id { get; set; }
    public string Elev { get; set; } = "";
    public string Svar { get; set; } = "";
    public DateTime Levert { get; set; } = DateTime.Now;
    public bool Last { get; set; } = false; // Last = Låst
    public int AssignmentId { get; set; }
    public Assignment? Assignment { get; set; }
}