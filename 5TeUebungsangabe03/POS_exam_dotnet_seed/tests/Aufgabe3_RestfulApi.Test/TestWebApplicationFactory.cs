using Aufgabe3_RestfulApi.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Aufgabe3_RestfulApi.Test;


public class TestWebApplicationFactory : WebApplicationFactory<Program> {
    

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // remove service
            var descriptor = services.First(d => d.ServiceType == typeof(IDemoService));
            services.Remove(descriptor);
            // Add service mock
            services.AddSingleton(DemoServiceMock);

        });
        builder.UseEnvironment("Testing");
    }

    public HttpClient Client => CreateClient();

    // Expose the mock so tests can configure it
    public IDemoService DemoServiceMock { get; private set; } = Substitute.For<IDemoService>();
}

