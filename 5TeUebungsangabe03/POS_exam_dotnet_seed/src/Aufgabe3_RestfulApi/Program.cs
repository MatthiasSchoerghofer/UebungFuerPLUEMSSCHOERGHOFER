
using Aufgabe3_RestfulApi.Services;
using FluentValidation;

namespace Aufgabe3_RestfulApi;

public class Program {
    public static void Main(string[] args)
    {
        // STEP 1: Configuring ASP.NET Core Services
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // (A) No controllers are needed for this task, but if you want to use them, just uncomment the line below.
        builder.Services.AddControllers(); // Uncomment for controllers

        builder.Services.AddValidation();
        builder.Services.AddScoped<IDemoService, DemoService>();

        // STEP 2: Configuring ASP.NET Core request pipeline
        var app = builder.Build();
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Assign controllers to routes.
        // (A) No controllers are needed for this task, but if you want to use them, just uncomment the line below.
        app.MapControllers(); // Uncomment for controllers.


        // (B) Comment the code below if you want to use controllers instead of minimal APIs.
        //app.MapGet("/api/demos", (IDemoService service) =>
        //{
        //    return Results.Ok(service.GetAll());
        //});

        app.Run();
    }
}
