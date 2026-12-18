using Sandbox.Api;
using Sandbox.Api.Behaviors;
using Sandbox.Email;
using Sandbox.Users;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddProblemDetails();
builder.Services.AddJwtBearerAuthentication();
builder.Services.AddHealthChecks();
builder.Services.AddApiDocumentation();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
});

builder.AddEmailModule();
builder.AddUsersModule();

var app = builder.Build();

app.UseRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapApiDocumentation();
app.MapHealthEndpoints();

app.MapUsersModule();

if (app.Environment.IsDevelopment())
{
    await app.MigrateEmailModuleAsync();
    await app.MigrateUsersModuleAsync();
}

await app.RunAsync();
