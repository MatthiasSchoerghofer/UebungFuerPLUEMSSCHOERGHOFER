using Aufgabe1_ORMapping.Model;
using Bogus;
using Bogus.DataSets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Aufgabe1_ORMapping.Infrastructure;


public class FitnessContext : DbContext {
    public FitnessContext(DbContextOptions<FitnessContext> options) : base(options) { }

    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Participation> Participations => Set<Participation>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<Trainer> Trainers =>  Set<Trainer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Visit>()
            .HasOne(v => v.Member)
            .WithMany(m => m.Visits);
        
        modelBuilder.Entity<Participation>()
            .HasOne(p => p.Member)
            .WithMany(m => m.Participations);
        
        modelBuilder.Entity<Room>()
            .HasMany(r => r.TrainingSessions)
            .WithOne(r => r.Room);
        
        modelBuilder.Entity<TrainingSession>()
            .HasMany(t =>t.Participations)
            .WithOne(p => p.TrainingSession);
        
        modelBuilder.Entity<Trainer>()
            .HasMany(t => t.Sessions)
            .WithOne(t => t.Trainer);

    }
}