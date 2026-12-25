using Icd11.Csharp.Api;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class BaseClient : IClassFixture<WebApplicationFactory<Program>>
{

    /// <summary>
    /// Inherited WebApplicationFactory instance
    /// </summary>
    /// <remarks>Use this instance to get services.
    /// See documentation <b>Readme</b> at the following Nuget package : https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.Testing</remarks>
    protected readonly WebApplicationFactory<Program> _factory;

    public BaseClient(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

}

