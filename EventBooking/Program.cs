using EventBooking.Application;
using EventBooking.Infrastructure;
using EventBooking.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure();
builder.Services.AddApplication();
builder.Services.AddPresentation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "EventBooking API v1");
    });
}

app.MapControllers();
app.Run();
