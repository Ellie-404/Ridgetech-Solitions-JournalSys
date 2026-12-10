using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("labtests")]
[Authorize(Policy = "Klinikk")]
public class LabTestsController : ControllerBase
{
    private readonly JournalDbContext _db;
    private readonly HistoryService _historikk;

    public LabTestsController(JournalDbContext db, HistoryService historikk)
    {
        _db = db;
        _historikk = historikk;
    }

    // GET /labtests
    // Henter alle prøver med pasient, lege og eventuelt svar.
    [HttpGet]
    public async Task<List<LabTest>> HentAlle()
    {
        return await _db.LabTests
            .Include(t => t.Patient)
            .Include(t => t.Doctor)
            .Include(t => t.Resultat)
            .ToListAsync();
    }

    // GET /labtests/appointment/{appointmentId}
    // Henter prøvene som hører til en bestemt time.
    [HttpGet("appointment/{appointmentId}")]
    public async Task<List<LabTest>> HentForTime(int appointmentId)
    {
        return await _db.LabTests
            .Where(t => t.AppointmentId == appointmentId)
            .Include(t => t.Resultat)
            .ToListAsync();
    }

    // POST /labtests
    // Bestiller en prøve, og logger bestillingen i historikken.
    [HttpPost]
    public async Task<ActionResult<LabTest>> Bestill(LabTest prove)
    {
        var pasientFinnes = await _db.Patients.AnyAsync(p => p.Id == prove.PatientId);
        var legeFinnes = await _db.Doctors.AnyAsync(d => d.Id == prove.DoctorId);

        if (!pasientFinnes || !legeFinnes)
            return BadRequest("Pasient eller lege finnes ikke.");

        var pasientAktiv = await _db.Patients.AnyAsync(p => p.Id == prove.PatientId && p.Aktiv);
        if (!pasientAktiv)
            return BadRequest("Pasienten er deaktivert og kan ikke endres.");

        _db.LabTests.Add(prove);
        await _db.SaveChangesAsync();

        await _historikk.Logg(prove.PatientId, prove.DoctorId, "Prøve bestilt", prove.Type);

        return prove;
    }

    // POST /labtests/{id}/resultat
    // Registrerer svar på en prøve (bare én gang), og logger det i historikken.
    [HttpPost("{id}/resultat")]
    public async Task<ActionResult<LabResult>> RegistrerSvar(int id, LabResult resultat)
    {
        var prove = await _db.LabTests
            .Include(t => t.Resultat)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (prove == null) return NotFound();
        if (prove.Resultat != null)
            return BadRequest("Denne prøven har allerede fått svar.");

        var pasientAktiv = await _db.Patients.AnyAsync(p => p.Id == prove.PatientId && p.Aktiv);
        if (!pasientAktiv)
            return BadRequest("Pasienten er deaktivert og kan ikke endres.");

        resultat.LabTestId = id;
        _db.LabResults.Add(resultat);
        await _db.SaveChangesAsync();

        await _historikk.Logg(prove.PatientId, prove.DoctorId, "Prøvesvar registrert", prove.Type);

        return resultat;
    }
}