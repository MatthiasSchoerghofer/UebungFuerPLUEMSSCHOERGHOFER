using Aufgabe3_RestfulApi;
using NSubstitute;
using SPG_Helper;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Aufgabe2_BusinessServices.DTOs;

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
        public async Task GetFullSessions_ReturnsSessions()
        {
            // Arrange
            IReadOnlyList<TrainingSessionDto> data =
            [
                new TrainingSessionDto(
                    1, "Yoga", new DateTime(2026, 12, 1), 10, 1)
            ];

            _factory.FitnessServiceMock
                .GetFullTrainingSessions()
                .Returns(Task.FromResult(data));

            // Act
            using HttpClient client = _factory.Client;

            var (status, result) =
                await client.GetHttpContent<TrainingSessionDto[]>(
                    "/api/fitness/sessions?status=voll");

            // Assert
            Assert.Equal(HttpStatusCode.OK, status.StatusCode);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(data[0], result[0]);
        }

        [Theory]
        [InlineData("/api/fitness/sessions")]
        [InlineData("/api/fitness/sessions?status=")]
        [InlineData("/api/fitness/sessions?status=Voll")]
        [InlineData("/api/fitness/sessions?status=frei")]
        public async Task GetFullSessions_UngueltigerStatus_LiefertBadRequest(string url)
        {
            using var client =  _factory.Client;
            //act
            using var response =  await client.GetAsync(url);
            //assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var meldung = await response.Content.ReadFromJsonAsync<string>();
            Assert.Contains("status=voll", meldung);
            
            await _factory.FitnessServiceMock.DidNotReceive().GetFullTrainingSessions();
        }

        [Fact]
        public async Task GetFullSessions_OhneVolleSessions_LiefertLeereListe()
        {
            // Arrange: Der Service findet keine volle Session.
            IReadOnlyList<TrainingSessionDto> sessions = [];
            _factory.FitnessServiceMock.GetFullTrainingSessions()
                .Returns(Task.FromResult(sessions));

            // Act: Die API mit dem gültigen Status aufrufen.
            using var client = _factory.Client;
            var (response, result) = await client.GetHttpContent<TrainingSessionDto[]>(
                "/api/fitness/sessions?status=voll");

            // Assert: Die Antwort enthält eine Liste mit null Einträgen.
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(result);
            Assert.Empty(result);

            await _factory.FitnessServiceMock.Received(1).GetFullTrainingSessions();
        }
}