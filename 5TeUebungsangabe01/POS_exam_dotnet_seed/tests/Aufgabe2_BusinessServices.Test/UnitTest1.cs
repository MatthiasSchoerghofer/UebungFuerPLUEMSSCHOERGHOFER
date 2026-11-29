using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices;
using Aufgabe2_BusinessServices.Services;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe2_BusinessServices.Test;

public class UnitTest1
{

    private FitnessContext GetEmptyContext()
    {
        var options = new DbContextOptionsBuilder<FitnessContext>()
            .UseSqlite("Data Source=:memory:").Options;
        
        var db = new  FitnessContext(options);

        db.Database.EnsureDeleted();
        db.Database.OpenConnection();
        db.Database.EnsureCreated();

        return db;
    }
    
    private void Seed(FitnessContext db)
    {
        var trainer = new Trainer(
            "Max", "Muster", "Fitness", false);

        var room = new Room("Room A", "Fitness");

        var premium = new Member(
            "Anna", "Muster", "anna@mail.at",
            "Premium", new DateTime(2026, 1, 1), true);

        var basic = new Member(
            "Peter", "Muster", "peter@mail.at",
            "Basic", new DateTime(2026, 1, 1), true);

        var full = new TrainingSession(
            new DateTime(2026, 12, 1),
            "Yoga", 60, 2, room, trainer);

        var notFull = new TrainingSession(
            new DateTime(2026, 12, 2),
            "Boxing", 60, 5, room, trainer);

        var p1 = new Participation(5, full, premium);
        var p2 = new Participation(4, full, basic);
        var p3 = new Participation(null, notFull, basic);

        db.Participations.AddRange(p1, p2, p3);

        db.SaveChanges();
        db.ChangeTracker.Clear();
    }


    [Fact]
    public async Task GetParticipationsOfMember_ReturnsCorrectData()
    {
        //Arrange
        using var db = GetEmptyContext();
        Seed(db);

        //Act
        var memberId = db.Members.FirstOrDefaultAsync(m => m.FirstName == "Petar").Id;

        var service = new FitnessService(db);
        
        var result = await service.GetParticipationsOfMember(memberId);
        
        //Assert
        Assert.NotNull(result);
        
        Assert.Equal(2, result.Count);
        
        Assert.All(result, p =>
            Assert.Equal(memberId, p.MemberId));
        
        Assert.Contains(result, p => p.Rating == 4);
        Assert.Contains(result, p => p.Rating == null);
    }
}
