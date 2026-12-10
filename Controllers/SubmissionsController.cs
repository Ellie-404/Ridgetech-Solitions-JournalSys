using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("submissions")]
[Authorize(Policy = "Klinikk")]
public class SubmissionsController : ControllerBase
{
    private readonly JournalDbContext _db;

    public SubmissionsController(JournalDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<Submission>> Lever(Submission svar)
    {
        var oppgaveFinnes = await _db.Assignments.AnyAsync(a => a.Id == svar.AssignmentId);
        if (!oppgaveFinnes)
            return BadRequest($"Oppgaven finnes ikke");

        svar.Elev = User.Identity?.Name ?? "";

        var eksisterende = await _db.Submissions.FirstOrDefaultAsync(s =>
            s.AssignmentId == svar.AssignmentId && s.Elev == svar.Elev);

        if (eksisterende != null && eksisterende.Last)
            return BadRequest("Besvarelsen er låst.");

        _db.Submissions.Add(svar);
        await _db.SaveChangesAsync();
        return svar;
    }

    [HttpPut("{id}/last")]
    [Authorize(Policy = "KunAdmin")]
    public async Task<IActionResult> SettLas(int id, bool last)
    {
        var svar = await _db.Submissions.FindAsync(id);
        if (svar == null) return NotFound();

        svar.Last = last;
        await _db.SaveChangesAsync();
        return NoContent();
    }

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