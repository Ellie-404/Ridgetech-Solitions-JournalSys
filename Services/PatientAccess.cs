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
        return await _db.Patients.AnyAsync(p => p.Id == patientId);
    }
}