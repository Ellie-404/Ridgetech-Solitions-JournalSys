namespace JournalSys.Models;

public class AssignmentRecipient
{
    public int Id { get; set; }

    public int AssignmentId { get; set; }
    public Assignment? Assignment { get; set; }
    
    public int UserId { get; set; }

    public int? PatientKopiId { get; set; }
    public Patient? PatientKopi { get; set; }
}