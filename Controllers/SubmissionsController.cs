using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JournalSys.Data;
using JournalSys.Models;

namespace JournalSys.Controllers;

[ApiController]
[Route("submissions")]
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

        _db.Submissions.Add(svar);
        await _db.SaveChangesAsync();
        return svar;
    }

}