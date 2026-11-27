using Microsoft.EntityFrameworkCore;
using RecallWatch.Api.Data;
using RecallWatch.Api.SeedData;
using RecallWatch.Api.Mapping;
using RecallWatch.Api.Repositories.Recalls;
using RecallWatch.Api.Services.Recalls;

// Creates the application and its configuration.
var builder = WebApplication.CreateBuilder(args);

// Registers Entity Framework and the SQL Server connection.
builder.Services.AddDbContext<RecallWatchDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// Registers API controllers and JSON Patch support.
builder.Services.AddControllers()
    .AddNewtonsoftJson();

// Registers Swagger for API documentation and testing.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registers AutoMapper and discovers mapping profiles
// for Products, Recalls and Retailer Notices.
builder.Services.AddAutoMapper(
    cfg => { },
    typeof(RecallProfile).Assembly);

// Registers the Recall repository for dependency injection.
builder.Services.AddScoped<
    IRecallRepository, RecallRepository>();

// Registers the Recall business-rule service.
builder.Services.AddScoped<
    IRecallService, RecallService>();

// Builds the application.
var app = builder.Build();

// Runs the database seeder only when explicitly requested.
if (app.Configuration.GetValue<bool>("SeedData"))
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<RecallWatchDbContext>();

    await DatabaseSeeder.SeedAsync(
        context,
        app.Environment.ContentRootPath);

    // Exits after seeding instead of starting the API.
    return;
}

// Enables Swagger in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enables authorization middleware.
app.UseAuthorization();

// Registers the REST API controllers.
app.MapControllers();

// Provides a health endpoint for deployment testing.
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "RecallWatch CA"
}));

// Starts the API.
app.Run();