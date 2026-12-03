namespace JournalSys.Models;

public class Patient
{
        public int Id { get; set; }
        public string Fornavn { get; set; } = "";
        public string Etternavn { get; set; } = "";
        public DateTime Fodselsdato { get; set; }
        public string Telefon { get; set; } = "";
        public string Personnummer { get; set; } = "";
        public string Adresse { get; set; } = "";
        public string? Eier { get; set; } // brukernavn til eleven, tom for lærerens originaler
        public int? KopiAvId { get; set; } // hvilken malpasient kopien kommer fra
}
