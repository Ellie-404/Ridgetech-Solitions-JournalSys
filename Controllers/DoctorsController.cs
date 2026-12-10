using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("doctors")]
[Authorize(Policy = "Klinikk")]
public class DoctorsController : ControllerBase
{
    private readonly JournalDbContext _db;

    public DoctorsController(JournalDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<List<Doctor>> HentAlle()
    {
        return await _db.Doctors.ToListAsync();
    }

    [HttpPost]
    public async Task<Doctor> LagNy(Doctor lege)
    {
        _db.Doctors.Add(lege);
        await _db.SaveChangesAsync();
        return lege;
    }
}