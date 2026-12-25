using Icd11.Csharp.Api.Icd11.Api;
using Icd11.Csharp.Api.Icd11.Clients;
using Icd11.Csharp.Api.Icd11.Configuration;
using Icd11.Csharp.Api.Icd11.WHO.WHOIcd11RestApiClient;
using Microsoft.Extensions.Options;
using WHOIcd11RestApi;

namespace Icd11.Csharp.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();


            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? (builder.Environment.IsDevelopment()
                    ? ["http://localhost:6029", "https://localhost:9194"]
                    : []);
            builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
                policy.WithOrigins(allowedOrigins).WithMethods("GET").AllowAnyHeader()));

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.Configure<Icd11Options>(
                builder.Configuration.GetSection("Icd11"));

            var icd11ClientId = builder.Configuration["Icd11:ClientId"];
            if (string.IsNullOrWhiteSpace(icd11ClientId))
            {
                throw new InvalidOperationException(
                    "The ICD-11 API ClientId is missing. Register an account at https://icd.who.int/icdapi and add Icd11:ClientId to user secrets.");
            }

            var icd11ClientSecret = builder.Configuration["Icd11:ClientSecret"];
            if (string.IsNullOrWhiteSpace(icd11ClientSecret))
            {
                throw new InvalidOperationException(
                    "The ICD-11 API ClientSecret is missing. Register an account at https://icd.who.int/icdapi and add Icd11:ClientSecret to user secrets.");
            }

            builder.Services.AddHttpClient<TokenClient>();

            builder.Services.AddTransient<Icd11ApiClient>();

            builder.Services.AddTransient<WhoAuthorizationHandler>();

            builder.Services.AddOutputCache();

            builder.Services.AddHttpClient<WHOIcd11RestClient>()
            .AddHttpMessageHandler<WhoAuthorizationHandler>()
            .AddTypedClient((httpClient, sp) =>
            {
                var options = sp.GetRequiredService<IOptions<Icd11Options>>().Value;
                return new WHOIcd11RestClient(options.WhoIcd11ApiBaseUrl, httpClient);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "Icd11.Csharp.Api v1");
                });

            }

            app.UseHttpsRedirection();
            app.UseCors();
            app.UseAuthorization();
            app.UseOutputCache();
            app.MapIcd11Endpoints();
            app.Run();
        }
    }
}
