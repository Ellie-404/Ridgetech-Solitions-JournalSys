using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("appointments")]
[Authorize(Policy = "Klinikk")]
public class AppointmentsController : ControllerBase
{
    private readonly JournalDbContext _db;
    private readonly HistoryService _historikk;
    private static readonly string[] GyldigeFarger = { "Ledig", "Vanlig", "Haster" };

    public AppointmentsController(JournalDbContext db, HistoryService historikk)
    {
        _db = db;
        _historikk = historikk;
    }

    private const int TimeLengdeMinutter = 30;
    private static readonly TimeSpan Apning = new(8, 0, 0);
    private static readonly TimeSpan Stenging = new(17, 0, 0);

    // Sjekker åpningstid, 30-minutters-ruter og overlapp. Returnerer feilmelding, eller null hvis OK.
    // ignorerId brukes ved redigering, så timen ikke regnes som i konflikt med seg selv.
    private async Task<string?> SjekkTidspunkt(int doctorId, DateTime tidspunkt, int? ignorerId = null)
    {
        var start = tidspunkt.TimeOfDay;
        var slutt = start + TimeSpan.FromMinutes(TimeLengdeMinutter);

        if (start < Apning || slutt > Stenging)
            return "Timer kan bare bookes mellom 08:00 og 17:00.";

        if (tidspunkt.Minute % TimeLengdeMinutter != 0 || tidspunkt.Second != 0)
            return "Timer må starte på hel eller halv time (for eksempel 10:00 eller 10:30).";

        // To timer overlapper hvis den ene starter før den andre slutter.
        // Siden alle timer er 30 min og starter på hel/halv time, er overlapp det samme som lik starttid,
        // men vi sjekker med intervall så det også fungerer hvis lengden endres senere.
        var nyStart = tidspunkt;
        var nySlutt = tidspunkt.AddMinutes(TimeLengdeMinutter);

        var overlapp = await _db.Appointments.AnyAsync(a =>
            a.DoctorId == doctorId &&
            !a.Avbestilt &&
            (ignorerId == null || a.Id != ignorerId) &&
            a.Tidspunkt > nyStart.AddMinutes(-TimeLengdeMinutter) &&
            a.Tidspunkt < nySlutt);

        if (overlapp)
            return "Legen har allerede en time som overlapper dette tidspunktet.";

        return null;
    }

    [HttpGet]
    public async Task<List<Appointment>> HentAlle()
    {
        return await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Appointment>> LagNy(Appointment time)
    {
        if (!GyldigeFarger.Contains(time.Farge))
            return BadRequest("Farge må være Ledig, Vanlig eller Haster.");

        var pasientFinnes = await _db.Patients.AnyAsync(p => p.Id == time.PatientId);
        var legeFinnes = await _db.Doctors.AnyAsync(d => d.Id == time.DoctorId);

        if (!pasientFinnes || !legeFinnes)
            return BadRequest("Pasient eller lege finnes ikke.");

        var pasientAktiv = await _db.Patients.AnyAsync(p => p.Id == time.PatientId && p.Aktiv);
        if (!pasientAktiv)
            return BadRequest("Pasienten er deaktivert og kan ikke endres.");

        var feil = await SjekkTidspunkt(time.DoctorId, time.Tidspunkt);
        if (feil != null)
            return BadRequest(feil);

        time.OpprettetAv = User.Identity?.Name ?? "";
        _db.Appointments.Add(time);
        await _db.SaveChangesAsync();

        foreach (var typeId in time.ProveTypeIds)
        {
            var type = await _db.LabTestTypes.FindAsync(typeId);
            if (type == null) continue;

            _db.LabTests.Add(new LabTest
            {
                Type = type.Navn,
                LabTestTypeId = type.Id,
                AppointmentId = time.Id,
                PatientId = time.PatientId,
                DoctorId = time.DoctorId
            });

            await _historikk.Logg(time.PatientId, time.DoctorId, "Prøve bestilt", type.Navn);
        }
        await _db.SaveChangesAsync();

        await _historikk.Logg(time.PatientId, time.DoctorId, "Time bestilt", $"Time {time.Tidspunkt:dd.MM.yyyy HH:mm}: {time.Arsak}");
        return time;
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Appointment>> Rediger(int id, Appointment oppdatert)
    {
        if (!GyldigeFarger.Contains(oppdatert.Farge))
            return BadRequest("Farge må være Ledig, Vanlig eller Haster.");

        var time = await _db.Appointments.FindAsync(id);
        if (time == null) return NotFound();

        var legeFinnes = await _db.Doctors.AnyAsync(d => d.Id == oppdatert.DoctorId);
        if (!legeFinnes)
            return BadRequest("Lege finnes ikke.");

        var pasientAktiv = await _db.Patients.AnyAsync(p => p.Id == time.PatientId && p.Aktiv);
        if (!pasientAktiv)
            return BadRequest("Pasienten er deaktivert og kan ikke endres.");

        var feil = await SjekkTidspunkt(oppdatert.DoctorId, oppdatert.Tidspunkt, id);
        if (feil != null)
            return BadRequest(feil);

        var gammeltTidspunkt = time.Tidspunkt;

        time.Tidspunkt = oppdatert.Tidspunkt;
        time.Arsak = oppdatert.Arsak;
        time.Farge = oppdatert.Farge;
        time.DoctorId = oppdatert.DoctorId;

        await _db.SaveChangesAsync();

        await _historikk.Logg(time.PatientId, time.DoctorId, "Time endret",
            $"Tidspunkt endret fra {gammeltTidspunkt:dd.MM.yyyy HH:mm} til {time.Tidspunkt:dd.MM.yyyy HH:mm}: {time.Arsak}");

        return time;
    }

    // Markerer timen som avbestilt (slettes ikke), og logger det i historikken.
    [HttpDelete("{id}/avbestill")]
    public async Task<IActionResult> Avbestill(int id)
    {
        var time = await _db.Appointments.FindAsync(id);
        if (time == null) return NotFound();
        if (time.Avbestilt) return BadRequest("Timen er allerede avbestilt.");

        var pasientAktiv = await _db.Patients.AnyAsync(p => p.Id == time.PatientId && p.Aktiv);
        if (!pasientAktiv)
            return BadRequest("Pasienten er deaktivert og kan ikke endres.");

        time.Avbestilt = true;
        await _db.SaveChangesAsync();

        await _historikk.Logg(time.PatientId, time.DoctorId, "Time avbestilt",
            $"Time {time.Tidspunkt:dd.MM.yyyy HH:mm}: {time.Arsak}");
        return NoContent();
    }
}
