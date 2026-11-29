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

    [Fact]
    public void Trainer_HasMultipleSessions()
    {
        using var db = GetEmptyDbContext();

        var trainer = new Trainer(
            "Max",
            "musti",
            "Ayri",
            true);

        var room = new Room("beidl", "kalt");
        
        var session1 = new TrainingSession(
            new DateTime(2026, 12, 1),
            "Yoga", 60, 10, room, trainer);
        
        var session2 = new TrainingSession(
            new DateTime(2026, 12, 2),
            "Yoga", 45, 15, room, trainer);
        
        db.TrainingSessions.AddRange(session1,session2);
        db.SaveChanges();
        
        db.ChangeTracker.Clear();
        
        var result = db.Trainers
            .Include(x => x.Sessions)
            .FirstOrDefault();
        
        Assert.NotNull(result);
        
        Assert.Equal(2, result.Sessions.Count);
        
        Assert.Contains(result.Sessions,
            s => s.DurationMinutes == 60);

        Assert.Contains(result.Sessions,
            s => s.DurationMinutes == 45);
    }
    
    [Fact]
    public void Trainer_WithoutFirstName_CannotBeSaved()
    {
        // Arrange
        using var db = GetEmptyDbContext();

        var trainer = new Trainer(
            "Max", "Muster", "Yoga", false);

        trainer.FirstName = null!;

        db.Trainers.Add(trainer);

        // Act & Assert
        Assert.Throws<DbUpdateException>(
            () => db.SaveChanges());
    }
}
