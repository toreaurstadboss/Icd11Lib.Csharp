using Icd11.Csharp.BlazorWasm.Client;
using Icd11.Csharp.BlazorWasm.Client.Configuration;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Options;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.Configure<Icd11Options>(
    builder.Configuration.GetSection("Icd11"));

builder.Services.AddScoped<Icd11ApiClient>(sp =>
{
    var options = sp.GetRequiredService<IOptions<Icd11Options>>().Value;
    var httpClient = new HttpClient
    {
        BaseAddress = new Uri(options.ApiBaseUrl)
    };

    return new Icd11ApiClient(httpClient);
});

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
