using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.Data;

// Creates the web application and its configuration.
var builder = WebApplication.CreateBuilder(args);

// Registers the database context and connects it to SQL Server.
// The connection string is retrieved from appsettings.json.
builder.Services.AddDbContext<RecallWatchDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Registers controllers and Newtonsoft JSON for HTTP PATCH support.
builder.Services.AddControllers()
    .AddNewtonsoftJson();

// Registers Swagger for API documentation and endpoint testing.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Builds the application after registering all required services.
var app = builder.Build();

// Enables Swagger while running in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enables authorization middleware.
app.UseAuthorization();

// Maps HTTP requests to the corresponding API controllers.
app.MapControllers();

// Provides a health endpoint to verify that the API is running.
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "RecallWatch CA"
}));

// Starts the application.
app.Run();