namespace JournalSys.Models;

public class Patient
{
    public int Id { get; set; }

    // Navn og identitet
    public string Fornavn { get; set; } = "";
    public string Mellomnavn { get; set; } = "";
    public string Etternavn { get; set; } = "";
    public DateTime Fodselsdato { get; set; }
    public string Personnummer { get; set; } = "";
    public string Kjonn { get; set; } = "";

    // Adresse og kontakt
    public string Adresse { get; set; } = "";
    public string PostNr { get; set; } = "";
    public string Kommune { get; set; } = "";
    public string Epost { get; set; } = "";
    public string Telefon { get; set; } = "";

    // Personlig og jobb
    public string Sivilstatus { get; set; } = "";
    public string Arbeidsgiver { get; set; } = "";
    public string Yrke { get; set; } = "";

    // Helse
    public string Fastlege { get; set; } = "";
    public string Legekontor { get; set; } = "";
    public string Allergier { get; set; } = "";
    public string Medisiner { get; set; } = "";
    public string TidligereSykdommer { get; set; } = "";

    // Elevkopier: Eier er brukernavnet, KopiAvId peker på malpasienten
    public string? Eier { get; set; }
    public int? KopiAvId { get; set; }
    public bool Aktiv { get; set; } = false;
}