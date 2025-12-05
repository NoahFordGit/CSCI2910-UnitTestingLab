using ApiAiBlazorLab.Services;
using System.Text.Json;
using Xunit;

namespace ApiAiBlazorLab.Tests
{
    public class CatFactServiceTests
    {
        [Fact]
        public async Task GetRandomFact_ReturnsFact()
        {
            var json = "{\"fact\":\"Cats sleep 16 hours a day.\",\"length\":32}";
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            var result = await service.GetRandomFactAsync();

            Assert.Equal("Cats sleep 16 hours a day.", result);
        }

        [Fact]
        public async Task GetRandomFact_MissingFactProperty()
        {
            var json = "{\"length\":32}";
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            var result = await service.GetRandomFactAsync();

            Assert.Equal("No cat fact received.", result);
        }

        [Fact]
        public async Task GetRandomFact_NullJson()
        {
            string? json = null;
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);
            var result = await service.GetRandomFactAsync();

            Assert.Equal("No cat fact received.", result);
        }

        [Fact]
        public async Task GetRandomFact_InvalidJson()
        {
            string? json = "{,}";
            var client = new HttpClient(new FakeHandler(json));
            var service = new CatFactService(client);

            await Assert.ThrowsAsync<JsonException>(() => service.GetRandomFactAsync());
        }
    }
}
