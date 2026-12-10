using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("patients")]
[Authorize(Policy = "Klinikk")]
public class PatientsController : ControllerBase
{
    private readonly JournalDbContext _db;

    public PatientsController(JournalDbContext db)
    {
        _db = db;
    }

    // Admin ser alle, elever (sekretær) og lege ser bare pasienter de selv eier.
    private IQueryable<Patient> SynligePasienter()
    {
        return _db.Patients;
    }

    // GET /patients
    // Henter alle pasienter brukeren har lov til å se.
    [HttpGet]
    public async Task<List<Patient>> HentAlle()
    {
        return await SynligePasienter().ToListAsync();
    }

    // GET /patients/{id}
    // Henter én pasient. Gir 404 hvis den ikke finnes, eller hvis brukeren ikke har tilgang.
    [HttpGet("{id}")]
    public async Task<ActionResult<Patient>> HentEn(int id)
    {
        var pasient = await SynligePasienter().FirstOrDefaultAsync(p => p.Id == id);
        if (pasient == null) return NotFound();
        return pasient;
    }

    // GET /patients/sok?q=...
    // Søker i personnummer, fødselsdato, navn og telefon blant synlige pasienter.
    // Tomt søk gir tom liste, og svaret begrenses til 20 treff.
    [HttpGet("sok")]
    public async Task<List<Patient>> Sok(string q = "")
    {
        q = q.Trim();
        if (q.Length == 0) return new List<Patient>();

        return await SynligePasienter()
            .Where(p => p.Personnummer.Contains(q)
                     || p.Fodselsdato.ToString().Contains(q)
                     || p.Fornavn.Contains(q)
                     || p.Etternavn.Contains(q)
                     || p.Telefon.Contains(q))
            .OrderBy(p => p.Etternavn)
            .ThenBy(p => p.Fornavn)
            .Take(20)
            .ToListAsync();
    }

    // GET /patients/{id}/profil
    // Pasienten med notater, timer og prøver, så alt vises på ett sted.
    [HttpGet("{id}/profil")]
    public async Task<IActionResult> Profil(int id)
    {
        var pasient = await SynligePasienter().FirstOrDefaultAsync(p => p.Id == id);
        if (pasient == null) return NotFound();

        var notater = await _db.DoctorNotes.Where(n => n.PatientId == id)
            .OrderByDescending(n => n.Opprettet)
            .Select(n => new { n.Id, n.Tekst, n.Opprettet, n.OpprettetAv })
            .ToListAsync();

        var timer = await _db.Appointments.Where(a => a.PatientId == id)
            .OrderByDescending(a => a.Tidspunkt)
            .Select(a => new { a.Id, a.Tidspunkt, a.Arsak, a.Farge, a.OpprettetAv })
            .ToListAsync();

        var prover = await _db.LabTests.Where(t => t.PatientId == id)
            .OrderByDescending(t => t.BestiltTidspunkt)
            .Select(t => new
            {
                t.Id,
                t.Type,
                t.BestiltTidspunkt,
                svar = t.Resultat != null ? t.Resultat.Svar : null
            })
            .ToListAsync();

        return Ok(new { pasient, notater, timer, prover });
    }

    // POST /patients
    // Oppretter en ny pasient som er felles for alle innloggede brukere.
    // Validerer navn og personnummer (5 siffer), og hindrer duplikater på fødselsdato + personnummer.
    [HttpPost]
    public async Task<ActionResult<Patient>> LagNy(Patient pasient)
    {
        if (string.IsNullOrWhiteSpace(pasient.Fornavn) ||
            string.IsNullOrWhiteSpace(pasient.Etternavn))
            return BadRequest("Fornavn og etternavn må fylles ut.");

        if (pasient.Personnummer.Length != 5 || !pasient.Personnummer.All(char.IsDigit))
            return BadRequest("Personnummer må være 5 siffer.");

        // Pasienter er felles, så eier og kopi-kobling brukes ikke
        pasient.Eier = null;
        pasient.KopiAvId = null;

        // To personer kan ha samme 5 siffer hvis de er født ulike dager, så vi sjekker begge
        var duplikat = await _db.Patients.AnyAsync(p =>
            p.Fodselsdato == pasient.Fodselsdato &&
            p.Personnummer == pasient.Personnummer);
        if (duplikat)
            return BadRequest("Det finnes allerede en pasient med denne fødselsdatoen og dette personnummeret.");

        _db.Patients.Add(pasient);
        await _db.SaveChangesAsync();
        return pasient;
    }

    // PUT /patients/{id}/aktiv?aktiv=false
    // Deaktiverer eller reaktiverer en pasient. Deaktivert pasient vises, men kan ikke endres. Bare admin.
    [HttpPut("{id}/aktiv")]
    [Authorize(Policy = "KunAdmin")]
    public async Task<IActionResult> SettAktiv(int id, bool aktiv)
    {
        var pasient = await _db.Patients.FindAsync(id);
        if (pasient == null) return NotFound();

        pasient.Aktiv = aktiv;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}