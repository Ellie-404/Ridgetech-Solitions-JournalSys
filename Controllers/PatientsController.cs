using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("patients")]
// [Authorize]
public class PatientsController : ControllerBase
{
    private readonly JournalDbContext _db;

    public PatientsController(JournalDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public async Task<List<Patient>> HentAlle()
    {
        return await _db.Patients.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Patient>> HentEn(int id)
    {
        var pasient = await _db.Patients.FindAsync(id);
        if (pasient == null) return NotFound();
        return pasient;
    }

    [HttpGet("sok")]
    public async Task<List<Patient>> Sok(string q = "")
    {
        q = q.Trim();
        if (q.Length == 0) return new List <Patient>();

        return await _db.Patients
            .Where(p => p.Fornavn.Contains(q)
            || p.Etternavn.Contains(q)
            || p.Personnummer.Contains(q)
            || p.Telefon.Contains(q))
        .OrderBy(p => p.Etternavn)
        .ThenBy(p => p.Fornavn)
        .Take(20)
        .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Patient>> LagNy(Patient pasient)
    {
        if (string.IsNullOrWhiteSpace(pasient.Fornavn) ||
        string.IsNullOrWhiteSpace(pasient.Etternavn))
        return BadRequest("Fornavn og etternavn må fylles ut.");

        if (pasient.Personnummer.Length != 11 || !pasient.Personnummer.All(char.IsDigit))
        return BadRequest("Personnummer må være 11 siffer.");

        if (await _db.Patients.AnyAsync(p => p.Personnummer == pasient.Personnummer))
        return BadRequest("Det finnes allerede en pasient med dette personnummeret.");

        _db.Patients.Add(pasient);
        await _db.SaveChangesAsync();
        return pasient;
    }
}
