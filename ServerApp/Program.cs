var builder = WebApplication.CreateBuilder(args);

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

// 3️⃣ API endpoint
app.MapGet("/api/productlist", () =>
{
    return new[]
    {
        new { id = 1, name = "Laptop", price = 1200.5, stock = 25 },
        new { id = 2, name = "Headphones", price = 50.0, stock = 100 }
    };
});

app.Run();
