var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Swagger / OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Custom Middleware: Logging Request Path & Response Status (Slide 11)
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request : {context.Request.Path}");
    await next(); // pass to next middleware
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});

// Custom Middleware: Branching pipeline for /health (Slide 11)
app.Map("/health", branch =>
{
    // Run: terminal middleware - never calls next
    branch.Run(async context =>
        await context.Response.WriteAsync("API is healthy"));
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
