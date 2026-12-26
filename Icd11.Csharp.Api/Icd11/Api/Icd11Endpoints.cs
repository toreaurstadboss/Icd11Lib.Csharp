using Icd11.Csharp.Api.Icd11.Clients;

namespace Icd11.Csharp.Api.Icd11.Api
{

    public static class Icd11Endpoints
    {

        private const int DefaultCacheDurationInMinutes = 45;

        public static void MapIcd11Endpoints(this WebApplication app)
        {
            app.MapGet("/api/icd11/search", async (string q, Icd11ApiClient icd11Client) =>
            {
                var result = await icd11Client.Search(q);
                return Results.Ok(result);
            })
            .WithName("SearchConcepts")
            .CacheOutput(policy => policy
                .Expire(TimeSpan.FromMinutes(DefaultCacheDurationInMinutes))
                .SetVaryByQuery("q"));

            app.MapGet("/api/icd11/lookup", async (string q, string? title, Icd11ApiClient icd11Client) =>
            {
                var result = await icd11Client.Lookup(q, title);
                return Results.Ok(result);
            })
            .WithName("LookupConcept")
            .CacheOutput(policy => policy
                .Expire(TimeSpan.FromMinutes(DefaultCacheDurationInMinutes))
                .SetVaryByQuery("q", "title"));

            app.MapGet("/api/icd11/gethierarchy", async (string id, Icd11ApiClient icd11Client) =>
            {
                var result = await icd11Client.GetHierarchy(id);
                return Results.Ok(result);
            })
            .WithName("GetHierarchy")
            .CacheOutput(policy => policy
                .Expire(TimeSpan.FromMinutes(DefaultCacheDurationInMinutes))
                .SetVaryByQuery("id"));



        }

    }

}
