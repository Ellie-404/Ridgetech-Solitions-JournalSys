using JournalSys.Data;
using JournalSys.Models;

namespace JournalSys.Services;

public class HistoryService
{
    private readonly JournalDbContext _db;
    private readonly IHttpContextAccessor _http;
    public HistoryService(JournalDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    public async Task Logg(int patientId, int? doctorId, string handling, string beskrivelse)
    {
        _db.HistoryEntries.Add(new HistoryEntry
        {
            PatientId = patientId,
            DoctorId = doctorId,
            Handling = handling,
            Beskrivelse = beskrivelse,
            Bruker = _http.HttpContext?.User.Identity?.Name ?? "ukjent"
        });
        await _db.SaveChangesAsync();
    }
}
