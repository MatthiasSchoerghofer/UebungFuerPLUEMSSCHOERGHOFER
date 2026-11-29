using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Test;

[CollectionDefinition("Sequential")]
public class SequentialCollection {
    // Intentionally empty. Using a fixture type is optional here.
    // The presence of this definition allows using [Collection("Sequential")] on test classes.
}

// Tests within the same collection never run in parallel!
[Collection("Sequential")]
public class Aufgabe1Test
{
    private readonly ITestOutputHelper output;

    public Aufgabe1Test(ITestOutputHelper output)
    {
        this.output = output;
    }

    private FitnessContext GetEmptyDbContext()
    {
        var options = new DbContextOptionsBuilder<FitnessContext>()
            .UseSqlite(@"Data Source=app.db")
            .LogTo(output.WriteLine)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .Options;

        var db = new FitnessContext(options);
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        return db;
    }
    
    [Fact]
    public void NewTrainerTest()
    {
        using var db = GetEmptyDbContext();

        var trainer = new Trainer("Max", "musti", "goy", true);
        
        db.Trainers.Add(trainer);
        db.SaveChanges();
        db.ChangeTracker.Clear();

        var result = db.Trainers.FirstOrDefault();
        
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Max", trainer.FirstName);
        Assert.Equal("musti", trainer.LastName);
        Assert.Equal("goy", trainer.Specialization);
        Assert.True(result.IsExternal);
    }
}
