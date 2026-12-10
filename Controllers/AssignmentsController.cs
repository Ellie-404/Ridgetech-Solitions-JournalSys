using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("assignments")]
[Authorize(Policy = "Klinikk")]
public class AssignmentsController : ControllerBase
{
    private readonly JournalDbContext _db;

    public AssignmentsController(JournalDbContext db)
    {
        _db = db;
    }

    // GET /assignments
    // Henter alle oppgaver, nyeste først. Bare for admin (lærer).
    [HttpGet]
    [Authorize(Policy = "KunAdmin")]
    public async Task<List<Assignment>> HentAlle()
    {
        return await _db.Assignments.OrderByDescending(a => a.Opprettet).ToListAsync();
    }

    // POST /assignments
    // Oppretter en ny oppgave. Bare for admin (lærer).
    [HttpPost]
    [Authorize(Policy = "KunAdmin")]
    public async Task<Assignment> LagNy(Assignment oppgave)
    {
        _db.Assignments.Add(oppgave);
        await _db.SaveChangesAsync();
        return oppgave;
    }

    // GET /assignments/{id}/submissions
    // Henter alle besvarelser på en oppgave. Bare for admin (lærer).
    [HttpGet("{id}/submissions")]
    [Authorize(Policy = "KunAdmin")]
    public async Task<List<Submission>> HentSvar(int id)
    {
        return await _db.Submissions
            .Where(s => s.AssignmentId == id)
            .OrderBy(s => s.Levert)
            .ToListAsync();
    }

    public class DelMed
    {
        public List<int> BrukerIds { get; set; } = new();
    }

    // POST /assignments/{id}/del
    // Deler oppgaven med valgte elever. Hver elev får sin egen kopi av malpasienten.
    // Bare for admin (lærer).
    [HttpPost("{id}/del")]
    [Authorize(Policy = "KunAdmin")]
    public async Task<ActionResult> Del(int id, DelMed del)
    {
        var oppgave = await _db.Assignments
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (oppgave == null) return NotFound();
        if (oppgave.Patient == null)
            return BadRequest("Oppgaven har ingen pasient å kopiere.");

        var mal = oppgave.Patient;

        var elever = await _db.Users
            .Where(u => del.BrukerIds.Contains(u.Id) && u.Rolle == "Sekretaer")
            .ToListAsync();

        foreach (var elev in elever)
        {
            var alleredeDelt = await _db.AssignmentRecipients
                .AnyAsync(r => r.AssignmentId == id && r.UserId == elev.Id);
            if (alleredeDelt) continue;

            var kopi = new Patient
            {
                Fornavn = mal.Fornavn,
                Mellomnavn = mal.Mellomnavn,
                Etternavn = mal.Etternavn,
                Fodselsdato = mal.Fodselsdato,
                Personnummer = mal.Personnummer,
                Kjonn = mal.Kjonn,
                Adresse = mal.Adresse,
                PostNr = mal.PostNr,
                Kommune = mal.Kommune,
                Epost = mal.Epost,
                Telefon = mal.Telefon,
                Sivilstatus = mal.Sivilstatus,
                Arbeidsgiver = mal.Arbeidsgiver,
                Yrke = mal.Yrke,
                Fastlege = mal.Fastlege,
                Legekontor = mal.Legekontor,
                Allergier = mal.Allergier,
                Medisiner = mal.Medisiner,
                TidligereSykdommer = mal.TidligereSykdommer,
                Eier = elev.Brukernavn,
                KopiAvId = mal.Id
            };
            _db.Patients.Add(kopi);
            await _db.SaveChangesAsync(); // trengs for å få id til kopien

            _db.AssignmentRecipients.Add(new AssignmentRecipient
            {
                AssignmentId = id,
                UserId = elev.Id,
                PatientKopiId = kopi.Id
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { delt = elever.Count });
    }

    // GET /assignments/mine
    // Henter oppgavene som er delt med innlogget elev, med id til elevens egen pasientkopi.
    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        var navn = User.Identity?.Name ?? "";
        var mine = await _db.AssignmentRecipients
            .Where(r => _db.Users.Any(u => u.Id == r.UserId && u.Brukernavn == navn))
            .Select(r => new
            {
                oppgaveId = r.AssignmentId,
                r.Assignment!.Tittel,
                r.Assignment.Oppgavetekst,
                pasientId = r.PatientKopiId
            })
            .ToListAsync();
        return Ok(mine);
    }
}