namespace RecallWatch.Client
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC controllers and views.
            builder.Services.AddControllersWithViews();

            // Register HttpClient for the Recall REST API.
            builder.Services.AddHttpClient("RecallApi", client =>
            {
                // Retrieve the API URL from appsettings.json.
                string baseUrl =
                    builder.Configuration["RecallApi:BaseUrl"]
                    ?? "https://localhost:7033/";

                client.BaseAddress = new Uri(
                    baseUrl.TrimEnd('/') + "/");

                // Retrieve the Apigee API key from configuration.
                string? apiKey =
                    builder.Configuration["RecallApi:ApiKey"];

                // Add authentication if an API key is configured.
                if (!string.IsNullOrWhiteSpace(apiKey))
                {
                    client.DefaultRequestHeaders.Add(
                        "x-api-key", apiKey);
                }

                // Set the maximum request waiting time.
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}