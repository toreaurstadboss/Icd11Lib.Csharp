using Icd11.Csharp.Api.Icd11.Api;
using Icd11.Csharp.Api.Icd11.Clients;
using Icd11.Csharp.Api.Icd11.Configuration;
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

            builder.Services.AddHttpClient<TokenClient>();

            builder.Services.AddHttpClient<Icd11ApiClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["Icd11:ApiBaseUrl"]!);
            });

            builder.Services.AddHttpClient<WHOIcd11RestClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["Icd11:ApiBaseUrl"]!);
            }).AddTypedClient((httpClient, sp) =>
            {
                var options = sp.GetRequiredService<IOptions<Icd11Options>>().Value;
                return new WHOIcd11RestClient(options.ApiBaseUrl, httpClient);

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
            app.MapIcd11Endpoints();
            app.Run();
        }
    }
}
