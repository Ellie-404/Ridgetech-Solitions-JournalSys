using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;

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

    [HttpGet]
    public async Task<List<Assignment>> HentAlle()
    {
        return await _db.Assignments.OrderByDescending(a => a.Opprettet).ToListAsync();
    }

    [HttpPost]
    [Authorize(Policy = "KunAdmin")]
    public async Task<Assignment> LagNy(Assignment oppgave)
    {
        _db.Assignments.Add(oppgave);
        await _db.SaveChangesAsync();
        return oppgave;
    }

    [HttpGet("{id}/submissions")]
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
                Etternavn = mal.Etternavn,
                Fodselsdato = mal.Fodselsdato,
                Telefon = mal.Telefon,
                Personnummer = mal.Personnummer,
                Adresse = mal.Adresse,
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
}