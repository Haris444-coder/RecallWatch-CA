// Creates the web application and allows us to configure its services
var builder = WebApplication.CreateBuilder(args);

// Adds controller support so we can create RESTful API endpoints.
// NewtonsoftJson is used to support partial updates through HTTP PATCH.
builder.Services.AddControllers()
    .AddNewtonsoftJson();

// Registers Swagger services to document and test our API endpoints.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Builds the application after registering the required services.
var app = builder.Build();

// Enables Swagger in the development environment.
// This allows us to view and test our API endpoints in a browser.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Adds authorization middleware to support endpoint access restrictions.
// Authentication and authorization policies can be configured later.
app.UseAuthorization();

// Maps incoming HTTP requests to their corresponding API controllers.
app.MapControllers();

// Creates a health check endpoint to verify that the API is running.
// This will also be useful when deploying and testing the API on AWS.
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "RecallWatch CA"
}));

// Starts the application and listens for incoming HTTP requests.
app.Run();