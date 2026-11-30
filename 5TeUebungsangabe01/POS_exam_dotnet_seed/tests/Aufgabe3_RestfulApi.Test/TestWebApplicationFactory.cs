using Aufgabe2_BusinessServices.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Aufgabe3_RestfulApi.Test;

public class TestWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Echtes Service entfernen
            var descriptor = services.First(d =>
                d.ServiceType == typeof(IFitnessService));

            services.Remove(descriptor);

            // Mock registrieren
            services.AddSingleton(FitnessServiceMock);
        });

        builder.UseEnvironment("Testing");
    }

    public HttpClient Client => CreateClient();

    public IFitnessService FitnessServiceMock { get; private set; }
        = Substitute.For<IFitnessService>();
}