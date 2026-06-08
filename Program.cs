using IlokaLab3_API.Data;
using IlokaLab3_API.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("крутая бд"));

// Add controllers - THIS IS CRITICAL!
builder.Services.AddControllers().AddJsonOptions((config) => {
    config.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });  // ← MUST HAVE

// Add Swagger
builder.Services.AddEndpointsApiExplorer();  // ← MUST HAVE
builder.Services.AddSwaggerGen();            // ← MUST HAVE

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // ← MUST HAVE
    app.UseSwaggerUI();    // ← MUST HAVE
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();      // ← MUST HAVE

app.Run();