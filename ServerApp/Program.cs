var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Register CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:5068")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// 2️⃣ Use CORS BEFORE mapping endpoints
app.UseCors("AllowClient");

// 3️⃣ API endpoint
app.MapGet("/api/products", () =>
{
    return new[]
    {
        new { id = 1, name = "Laptop", price = 1200.5, stock = 25 },
        new { id = 2, name = "Headphones", price = 50.0, stock = 100 }
    };
});

app.Run();
