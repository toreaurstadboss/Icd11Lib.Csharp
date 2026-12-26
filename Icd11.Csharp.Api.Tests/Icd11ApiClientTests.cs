using AwesomeAssertions;
using Icd11.Csharp.Api;
using Icd11.Csharp.Api.Icd11.Clients;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Icd11.Csharp.Api.Tests;

public class Icd11ApiClientTests : BaseClient
{

    public Icd11ApiClientTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Theory]
    [InlineData("Diabetes mellitus", "diabetes")]
    public async Task SearchReturnsResultWithExpectedTitle(string query, string expectedSubstringTitle)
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


    [Theory]
    [InlineData("mms")]
    public async Task GetHierarchyTopLevelReturnsExpected(string query)
    {
        // Arrange
        var client = _factory.Services.GetRequiredService<Icd11ApiClient>();

        // Act
        var response = await client.GetHierarchy(query);

        // Assert
        response.Should().NotBeNull();
    }

    [Theory]
    [InlineData("http://id.who.int/icd/release/11/2026-01/mms/1435254666")]
    public async Task GetChapter08TopEntitiesReturnsExpected(string query)
    {
        // Arrange
        var client = _factory.Services.GetRequiredService<Icd11ApiClient>();

        // Act
        var response = await client.GetHierarchy(query);

        // Assert
        response.Should().NotBeNull();
    }



}