using Aufgabe3_RestfulApi;
using NSubstitute;
using SPG_Helper;
using System.Net;
using System.Text.Json;

namespace Aufgabe3_RestfulApi.Test;

[CollectionDefinition("Sequential")]
public class SequentialCollection {
    // Intentionally empty. Using a fixture type is optional here.
    // The presence of this definition allows using [Collection("Sequential")] on test classes.
}

[Collection("Sequential")]
public class Aufgabe3Tests : IDisposable {
    private readonly TestWebApplicationFactory _factory;

    public Aufgabe3Tests()
    {
        _factory = new TestWebApplicationFactory();
    }

    public void Dispose()
    {
        _factory?.Dispose();
    }


    [Fact]
    public async Task Get_ReturnsAll()
    {
        List<string> data = ["Test", "Aufgabe3"];
        _factory.DemoServiceMock.GetAll().Returns(data);

        // Act
        using HttpClient client = _factory.Client;
        var (status, result) = await client.GetHttpContent<string[]>("/api/demos");

        // Assert
        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
    }
}