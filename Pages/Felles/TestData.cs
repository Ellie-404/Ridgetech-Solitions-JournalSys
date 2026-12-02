namespace JournalSys;


public class TestPatient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Fnr { get; set; } = "";
    public DateTime BirthDate { get; set; }
}

public static class TestData
{
    public static readonly List<TestPatient> Patients = new()
    {
        new TestPatient { Id = 1, Name = "Test Testesen", Fnr = "01019012345", BirthDate = new DateTime(1990, 1, 1) },
        new TestPatient { Id = 2, Name = "Kari Nordmann", Fnr = "12058554321", BirthDate = new DateTime(1985, 5, 12) },
        new TestPatient { Id = 3, Name = "Ola Hansen",    Fnr = "30110198765", BirthDate = new DateTime(2001, 11, 30) }
    };

    public static void Add(TestPatient p)
    {
        p.Id = Patients.Count == 0 ? 1 : Patients.Max(x => x.Id) + 1;
        Patients.Add(p);
    }
}

