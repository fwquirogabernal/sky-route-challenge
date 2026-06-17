using System.Text.Json.Serialization;
using SkyRoute.Api.Common;
using SkyRoute.Api.Endpoints;
using SkyRoute.Application;
using SkyRoute.Infrastructure;
using SkyRoute.Integration;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCors = "frontend";

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddIntegration();

// Serialize enums as strings (e.g. "Economy", "Passport") so the API contract is human-readable.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options => options.AddPolicy(FrontendCors, policy =>
    policy.WithOrigins("http://localhost:4200")
          .AllowAnyHeader()
          .AllowAnyMethod()));

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(FrontendCors);

app.MapFlightEndpoints();
app.MapBookingEndpoints();

app.Run();

// Exposed so the integration test project can spin up the API via WebApplicationFactory.
public partial class Program;
