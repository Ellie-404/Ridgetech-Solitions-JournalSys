using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JournalSys.Data;
using JournalSys.Models;

namespace JournalSys.Controllers;

[ApiController]
[Route("users")]
[Authorize(Policy = "KunAdmin")]
public class UsersController : ControllerBase
{
    private readonly JournalDbContext _db;
    private static readonly string[] GyldigeRoller = new[] { "Lege", "Sekretaer", "Admin" };

    public UsersController(JournalDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> HentAlle()
    {
        var brukere = await _db.Users
            .OrderBy(u => u.Brukernavn)
            .Select(u => new { u.Id, u.Brukernavn, u.Rolle })
            .ToListAsync();
        return Ok(brukere);
    }

    public class NyBruker
    {
        public string Brukernavn { get; set; } = "";
        public string Passord { get; set; } = "";
        public string Rolle { get; set; } = "Sekretaer";
    }

    [HttpPost]
    public async Task<IActionResult> Opprett(NyBruker ny)
    {
        if(string.IsNullOrWhiteSpace(ny.Brukernavn))
            return BadRequest("Brukernavn må fylles ut.");
            if(ny.Passord.Length < 8)
            return BadRequest("Passord må være minst 8 tegn.");
            if(!GyldigeRoller.Contains(ny.Rolle))
            return BadRequest("Rolle må være Lege, Sekretaer eller Admin.");
            if(await _db.Users.AnyAsync(u => u.Brukernavn == ny.Brukernavn))
            return BadRequest("Brukernavn er allerede i bruk.");

        var bruker = new User { Brukernavn = ny.Brukernavn.Trim(), Rolle = ny.Rolle };
        bruker.PassordHash = new PasswordHasher<User>().HashPassword(bruker, ny.Passord);

        _db.Users.Add(bruker);
        await _db.SaveChangesAsync();
        return Ok(new { bruker.Id, bruker.Brukernavn, bruker.Rolle });
    }

    public class NyttPassord
    {
        public string Passord { get; set; } = "";
    }

    [HttpPut("{id}/passord")]
    public async Task<IActionResult> NullstillPassord(int id, NyttPassord nytt)
    {
        var bruker = await _db.Users.FindAsync(id);
        if (bruker == null) return NotFound();
        if (nytt.Passord.Length < 8)
            return BadRequest("Passord må være minst 8 tegn.");

        bruker.PassordHash = new PasswordHasher<User>().HashPassword(bruker, nytt.Passord);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Slett(int id)
    {
        var bruker = await _db.Users.FindAsync(id);
        if (bruker == null) return NotFound();

        // Hindrer at Admin sletter seg selv og låser ut alle
        if(bruker.Brukernavn == User.Identity?.Name)
            return BadRequest("Du kan ikke slette deg selv.");

        _db.Users.Remove(bruker);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
