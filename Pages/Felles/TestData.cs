namespace JournalSys;

public class TestPatient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime BirthDate { get; set; }
}

// MIDLERTIDIG: testdata til frontend. Erstattes med database når backend er klar.

public static class TestData
{
    public static readonly List<TestPatient> Patients = new()
    {
        new TestPatient { Id = 1, Name = "Test Testesen", BirthDate = new DateTime(1990, 1, 1) },
        new TestPatient { Id = 2, Name = "Kari Nordmann", BirthDate = new DateTime(1985, 5, 12) },
        new TestPatient { Id = 3, Name = "Ola Hansen",    BirthDate = new DateTime(2001, 11, 30) }
    };
}