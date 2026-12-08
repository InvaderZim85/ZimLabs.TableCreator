using Bogus;

using System.Data;

namespace Demo;

/// <summary>
/// Provides several helper functions
/// </summary>
internal static class Helper
{
    public static Person CreatePersonEntry()
    {
        var random = new Random();
        return new Person
        {
            Id = 1,
            Name = "Philip J. Fry",
            Title = "",
            DepartmentId = 1,
            Locked = false,
            SomeValue = random.Next(1000, 10000),
            SomeDate = DateTime.Now.AddDays(random.Next(1, 30))
        };
    }

    public static List<Person> CreatePersonList()
    {
        var faker = new Faker<Person>("de")
            .RuleFor(p => p.Id, f => f.IndexFaker + 1)
            .RuleFor(p => p.Name, f => f.Name.FullName())
            .RuleFor(p => p.Title, f => f.PickRandom("", "Dr.", "Prof."))
            .RuleFor(p => p.DepartmentId, f => f.Random.Int(1, 5))
            .RuleFor(p => p.Locked, f => f.Random.Bool())
            .RuleFor(p => p.SomeValue, f => f.Random.Int(1000, 9999))
            .RuleFor(p => p.SomeDate, f => f.Date.Between(
                new DateTime(2025, 1, 1), new DateTime(2025, 12, 31)))
            .RuleFor(p => p.SomeNullableValue, f => f.Random.Bool() ? null : f.Lorem.Word());

        return faker.UseSeed(42).Generate(20);
    }

    public static DataTable CreatePersonTable()
    {
        // Create a table
        var dataTable = new DataTable("Persons");
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Title", typeof(string));
        dataTable.Columns.Add("DepartmentId", typeof(int));
        dataTable.Columns.Add("Locked", typeof(bool));
        dataTable.Columns.Add("SomeValue", typeof(int));
        dataTable.Columns.Add("SomeDate", typeof(DateTime));

        // Add some rows...
        var personList = CreatePersonList();

        foreach (var person in personList)
        {
            dataTable.Rows.Add(person.Id,
                person.Name,
                person.Title,
                person.DepartmentId,
                person.Locked,
                person.SomeValue,
                person.SomeDate);
        }

        return dataTable;
    }
}