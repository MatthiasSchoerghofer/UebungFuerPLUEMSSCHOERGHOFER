using Aufgabe3_RestfulApi.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace Aufgabe3_RestfulApi.Test;

public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    public IVehicleService VehicleService { get; } = Substitute.For<IVehicleService>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IVehicleService>();
            services.AddSingleton(VehicleService);
        });
    }
}
