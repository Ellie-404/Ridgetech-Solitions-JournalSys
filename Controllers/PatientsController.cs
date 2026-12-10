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

    // Hjelpemetode: returnerer bare pasientene innlogget bruker har lov til å se.
    // Admin og lege ser alle, elever (sekretær) ser bare pasienter de selv eier.
    private IQueryable<Patient> SynligePasienter()
    {
        if (User.IsInRole("Admin") || User.IsInRole("Lege"))
            return _db.Patients;

        var navn = User.Identity?.Name ?? "";
        return _db.Patients.Where(p => p.Eier == navn);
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

    // POST /patients
    // Oppretter en ny pasient etter å ha validert navn og personnummer.
    // Serveren setter eier selv: elever blir eier, admin og lege lager pasienter uten eier (maler).
    // Duplikatsjekken gjelder bare innenfor samme eier, så elevkopier ikke kolliderer med malen.
    [HttpPost]
    public async Task<ActionResult<Patient>> LagNy(Patient pasient)
    {
        if (string.IsNullOrWhiteSpace(pasient.Fornavn) ||
            string.IsNullOrWhiteSpace(pasient.Etternavn))
            return BadRequest("Fornavn og etternavn må fylles ut.");

        if (pasient.Personnummer.Length != 5 || !pasient.Personnummer.All(char.IsDigit))
            return BadRequest("Personnummer må være 5 siffer.");

        // Overstyrer det klienten sender, så ingen kan opprette pasienter på vegne av andre
        pasient.KopiAvId = null;
        pasient.Eier = User.IsInRole("Sekretaer") ? User.Identity?.Name : null;

        // To personer kan ha samme 5 siffer hvis de er født ulike dager, så vi sjekker begge
        var duplikat = await _db.Patients.AnyAsync(p =>
            p.Fodselsdato == pasient.Fodselsdato &&
            p.Personnummer == pasient.Personnummer &&
            p.Eier == pasient.Eier);
        if (duplikat)
            return BadRequest("Det finnes allerede en pasient med denne fødselsdatoen og dette personnummeret.");

        _db.Patients.Add(pasient);
        await _db.SaveChangesAsync();
        return pasient;
    }
}