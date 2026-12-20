using Icd11.Csharp.Api.Icd11.Clients;

namespace Icd11.Csharp.Api.Icd11.Api
{

    public static class Icd11Endpoints
    {

        public static void MapIcd11Endpoints(this WebApplication app)
        {
            app.MapGet("/api/icd11/search", async (string q, Icd11ApiClient icd11Client) =>
            {
                var result = await icd11Client.Search(q);
                return Results.Ok(result);
            })
            .WithName("SearchConcepts");

            app.MapGet("/api/icd11/lookup", async (string q, string? title, Icd11ApiClient icd11Client) =>
            {
                var result = await icd11Client.Lookup(q, title);
                return Results.Ok(result);
            })
           .WithName("LookupConcept");
        }

    }

}
