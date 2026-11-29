
using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.Cmds;
using Aufgabe2_BusinessServices.Services;
using Aufgabe3_RestfulApi.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe3_RestfulApi;

public class Program {
    public static void Main(string[] args)
    {
        // STEP 1: Configuring ASP.NET Core Services
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // (A) No controllers are needed for this task, but if you want to use them, just uncomment the line below.
        //builder.Services.AddControllers(); // Uncomment for controllers
        builder.Services.AddDbContext<FitnessContext>(options =>
            options.UseSqlite("Data Source=fitness.db"));
        
        builder.Services.AddValidation();
        builder.Services.AddScoped<IDemoService, DemoService>();
        builder.Services.AddScoped<IFitnessService, FitnessService>();

        // STEP 2: Configuring ASP.NET Core request pipeline
        var app = builder.Build();
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Assign controllers to routes.
        // (A) No controllers are needed for this task, but if you want to use them, just uncomment the line below.
        //app.MapControllers(); // Uncomment for controllers.


        // (B) Comment the code below if you want to use controllers instead of minimal APIs.
        //app.MapGet("/api/demos", (IDemoService service) =>
        //{
        //    return Results.Ok(service.GetAll());
        //});
        

        app.MapGet("/api/trainer", (FitnessContext db) =>
        {
            var trainers = db.Trainers.ToListAsync();
            
            return trainers;
        });

        app.MapGet("/api/trainer/{id:int}", async (FitnessContext db, int id) =>
        {
            var trainer = await db.Trainers.FindAsync(id);

            if (trainer is null)
            {
                return Results.NotFound();
            }
            
            return Results.Ok(trainer);
        });

        app.MapPost("/api/trainer", async (TrainerCmd input, FitnessContext db) =>
        {
            var trainer = new Trainer(
                input.FirstName,
                input.LastName,
                input.Specialization,
                input.IsExternal);
            
            db.Trainers.Add(trainer);
            await db.SaveChangesAsync();
            return Results.Created($"/api/trainer/{trainer.Id}", trainer);
        });
        
        app.MapPut("/api/trainer/{id:int}", async (int id, TrainerCmd input, FitnessContext db) =>
        {
            var trainer = await db.Trainers.FindAsync(id);

            if (trainer is null)
            {
                return Results.NotFound();
            }
            
            trainer.FirstName = input.FirstName;
            trainer.LastName = input.LastName;
            trainer.Specialization = input.Specialization;
            trainer.IsExternal = input.IsExternal;
            
            await db.SaveChangesAsync();
            return Results.Ok();
        });

        app.MapDelete("/api/trainer/{id:int}", async (FitnessContext db, int id) =>
        {
            var trainer = await db.Trainers.FindAsync(id);

            if (trainer is null)
            {
                return Results.NotFound();
            }

            var sesh = await db.TrainingSessions
                .AnyAsync(t => t.Trainer.Id == trainer.Id);

            if (sesh)
            {
                return Results.Conflict();
            }
            
            db.Trainers.Remove(trainer);
            
            return Results.Ok(trainer);
        });
        
        
        app.MapGet("/api/fitness/sessions", async (string? status, IFitnessService service) =>
        {
            if (status != "voll")
            {
                return Results.BadRequest("Verwende den Query-Parameter status=voll.");
            }

            var sessions = await service.GetFullTrainingSessions();

            return Results.Ok(sessions);
        });
        
        
        app.Run();
    }
}
