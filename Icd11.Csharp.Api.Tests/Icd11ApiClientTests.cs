using AwesomeAssertions;
using Icd11.Csharp.Api;
using Icd11.Csharp.Api.Icd11.Clients;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class Icd11ApiClientTests : BaseClient
{

    public Icd11ApiClientTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Theory]
    [InlineData("Diabetes mellitus", "diabetes")]
    public async Task Get_EndpointsReturnSuccessAndCorrectContentType(string query, string expectedSubstringTitle)
    {
        // Arrange
        var client = _factory.Services.GetRequiredService<Icd11ApiClient>();

        // Act
        var response = await client.Search(query);

        // Assert
        response.Should().NotBeNull();
        response!.Count().Should().BePositive();
        response!.Should().Contain(x => x.Title != null && x.Title.Contains(expectedSubstringTitle, StringComparison.OrdinalIgnoreCase));
    }

}