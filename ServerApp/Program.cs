using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMemoryCache();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// 2️⃣ Use CORS BEFORE mapping endpoints
app.UseCors();

// Copilot helped refactor the API endpoint to return
// a standardized JSON structure with nested objects.

// 3️⃣ API endpoint
app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    return cache.GetOrCreate("products", entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

        return new[]
        {
            new
            {
                Id = 1,
                Name = "Laptop",
                Price = 1200.50,
                Stock = 25,
                Category = new { Id = 101, Name = "Electronics" }
            },
            new
            {
                Id = 2,
                Name = "Headphones",
                Price = 50.00,
                Stock = 100,
                Category = new { Id = 102, Name = "Accessories" }
            }
        };
    });
});


app.Run();
// Copilot assisted in introducing IMemoryCache to reduce redundant API calls
// by caching the product list with a time-based expiration policy.
