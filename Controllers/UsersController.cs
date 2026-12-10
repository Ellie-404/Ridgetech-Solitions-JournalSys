using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JournalSys.Data;
using JournalSys.Models;
using JournalSys.Services;

namespace JournalSys.Controllers;

[ApiController]
[Route("users")]
[Authorize(Policy = "KunAdmin")]
public class UsersController : ControllerBase
{
    private readonly JournalDbContext _db;

    // Admin kan ikke opprettes via skjemaet, bare Lege og Sekretaer
    private static readonly string[] GyldigeRoller = { "Lege", "Sekretaer" };

    public UsersController(JournalDbContext db)
    {
        _db = db;
    }

    // GET /users
    // Lister alle brukere. PassordHash sendes aldri ut.
    [HttpGet]
    public async Task<IActionResult> HentAlle()
    {
        var brukere = await _db.Users
            .OrderBy(u => u.Brukernavn)
            .Select(u => new { u.Id, u.Brukernavn, u.Rolle, u.Fornavn, u.Etternavn, u.Epost, u.Aktiv })
            .ToListAsync();
        return Ok(brukere);
    }

    public class NyBruker
    {
        public string Rolle { get; set; } = "";
        public string Fornavn { get; set; } = "";
        public string Etternavn { get; set; } = "";
        public string Epost { get; set; } = "";
        public string Brukernavn { get; set; } = "";
        public string Passord { get; set; } = "";
    }

    public class OppdaterBruker
    {
        public string Rolle { get; set; } = "";
        public string Fornavn { get; set; } = "";
        public string Etternavn { get; set; } = "";
        public string Epost { get; set; } = "";
        public string Brukernavn { get; set; } = "";
        public string? Passord { get; set; }   // null = behold gammelt passord
    }

    // POST /users
    // Oppretter bruker etter samme regler som skjemaet viser.
    // Lager også en rad i Doctors når rollen er Lege, så legen kan velges ved timebestilling.
    [HttpPost]
    public async Task<IActionResult> Opprett(NyBruker ny)
    {
        var brukernavn = ny.Brukernavn.Trim();
        var fornavn = ny.Fornavn.Trim();
        var etternavn = ny.Etternavn.Trim();
        var epost = ny.Epost.Trim();

        if (!GyldigeRoller.Contains(ny.Rolle))
            return BadRequest("Rolle må være Lege eller Sekretaer.");

        if (fornavn.Length == 0 || etternavn.Length == 0)
            return BadRequest("Fornavn og etternavn må fylles ut.");

        if (!ErGyldigEpost(epost))
            return BadRequest("E-postadressen er ikke gyldig.");

        if (!Regex.IsMatch(brukernavn, @"^[A-Za-z0-9._]{3,}$"))
            return BadRequest("Brukernavn må være minst 3 tegn, og kan bare inneholde bokstaver, tall, punktum og understrek.");

        var passordFeil = SjekkPassord(ny.Passord);
        if (passordFeil != null)
            return BadRequest(passordFeil);

        // Sammenligner uten hensyn til store/små bokstaver, så "Ola" og "ola" ikke begge finnes
        var finnes = await _db.Users.AnyAsync(u => u.Brukernavn.ToLower() == brukernavn.ToLower());
        if (finnes)
            return Conflict("Brukernavnet er allerede i bruk.");

        var bruker = new User
        {
            Brukernavn = brukernavn,
            Rolle = ny.Rolle,
            Fornavn = fornavn,
            Etternavn = etternavn,
            Epost = epost
        };
        bruker.PassordHash = new PasswordHasher<User>().HashPassword(bruker, ny.Passord);
        _db.Users.Add(bruker);

        if (ny.Rolle == "Lege")
        {
            _db.Doctors.Add(new Doctor
            {
                Fornavn = fornavn,
                Etternavn = etternavn,
                Spesialitet = "Allmennlege"
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { bruker.Id, bruker.Brukernavn, bruker.Rolle, bruker.Fornavn, bruker.Etternavn, bruker.Epost });
    }

    public class NyttPassord
    {
        public string Passord { get; set; } = "";
    }

    // PUT /users/{id}/passord
    // Nullstiller passordet til en bruker, med samme passordkrav som ved opprettelse.
    [HttpPut("{id}/passord")]
    public async Task<IActionResult> NullstillPassord(int id, NyttPassord nytt)
    {
        var bruker = await _db.Users.FindAsync(id);
        if (bruker == null) return NotFound();

        var passordFeil = SjekkPassord(nytt.Passord);
        if (passordFeil != null)
            return BadRequest(passordFeil);

        bruker.PassordHash = new PasswordHasher<User>().HashPassword(bruker, nytt.Passord);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PUT /users/{id}
    // Oppdaterer navn, e-post, rolle og eventuelt passord.
    // Brukernavn kan IKKE endres, siden Eier, Elev og Bruker i andre tabeller lagrer det som tekst.
    // Passord er valgfritt: null eller tomt betyr at det gamle beholdes.
    [HttpPut("{id}")]
    public async Task<IActionResult> Oppdater(int id, OppdaterBruker ny)
    {
        var bruker = await _db.Users.FindAsync(id);
        if (bruker == null) return NotFound();

        if (bruker.Rolle != "Admin" && !GyldigeRoller.Contains(ny.Rolle))
            return BadRequest("Rolle må være Lege eller Sekretaer.");
        if (ny.Fornavn.Trim().Length == 0 || ny.Etternavn.Trim().Length == 0)
            return BadRequest("Fornavn og etternavn må fylles ut.");
        if (!ErGyldigEpost(ny.Epost.Trim()))
            return BadRequest("E-postadressen er ikke gyldig.");

        if (!string.IsNullOrEmpty(ny.Passord))
        {
            var feil = SjekkPassord(ny.Passord);
            if (feil != null) return BadRequest(feil);
            bruker.PassordHash = new PasswordHasher<User>().HashPassword(bruker, ny.Passord);
        }

        // Admin beholder alltid rollen sin
        if (bruker.Rolle != "Admin") bruker.Rolle = ny.Rolle;
        bruker.Fornavn = ny.Fornavn.Trim();
        bruker.Etternavn = ny.Etternavn.Trim();
        bruker.Epost = ny.Epost.Trim();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PUT /users/{id}/aktiv?aktiv=true
    // Aktiverer eller deaktiverer en bruker. Admin kan ikke deaktivere seg selv.
    [HttpPut("{id}/aktiv")]
    public async Task<IActionResult> SettAktiv(int id, bool aktiv)
    {
        var bruker = await _db.Users.FindAsync(id);
        if (bruker == null) return NotFound();

        if (bruker.Brukernavn == User.Identity?.Name)
            return BadRequest("Du kan ikke deaktivere din egen bruker.");

        bruker.Aktiv = aktiv;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /users/{id}
    // Sletter en bruker. Admin kan ikke slette seg selv.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Slett(int id)
    {
        var bruker = await _db.Users.FindAsync(id);
        if (bruker == null) return NotFound();

        if (bruker.Brukernavn == User.Identity?.Name)
            return BadRequest("Du kan ikke slette din egen bruker.");

        _db.Users.Remove(bruker);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Passordreglene fra skjemaet: minst 8 tegn, én stor, én liten og ett tall
    private static string? SjekkPassord(string passord)
    {
        if (passord.Length < 8) return "Passord må være minst 8 tegn.";
        if (!passord.Any(char.IsUpper)) return "Passord må ha minst én stor bokstav.";
        if (!passord.Any(char.IsLower)) return "Passord må ha minst én liten bokstav.";
        if (!passord.Any(char.IsDigit)) return "Passord må ha minst ett tall.";
        return null;
    }

    private static bool ErGyldigEpost(string epost)
    {
        if (string.IsNullOrWhiteSpace(epost)) return false;
        try { return new MailAddress(epost).Address == epost; }
        catch { return false; }
    }
}