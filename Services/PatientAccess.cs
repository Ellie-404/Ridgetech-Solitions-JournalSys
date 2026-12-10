using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using JournalSys.Data;

namespace JournalSys.Services;

public class PatientAccess
{
    private readonly JournalDbContext _db;
    private readonly IHttpContextAccessor _http;

    public PatientAccess(JournalDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    public async Task<bool> KanSe(int patientId)
    {
        var bruker = _http.HttpContext?.User;
        if (bruker == null) return false;

        if (bruker.IsInRole("Admin") || bruker.IsInRole("Lege"))
            return await _db.Patients.AnyAsync(p => p.Id == patientId);

        var navn = bruker.Identity?.Name ?? "";
        return await _db.Patients.AnyAsync(p => p.Id == patientId && p.Eier == navn);
    }
}