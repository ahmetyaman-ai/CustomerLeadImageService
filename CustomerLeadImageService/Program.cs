using CustomerLeadImageService.Infrastructure;
using CustomerLeadImageService.Application.Images;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger + XML comments
builder.Services.AddSwaggerGen(options =>
{
    var xml = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xml));
});

// *** InMemory DbContext kaydý ***
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("CustomerLeadImageDb"));

// Ýþ mantýðý servisi
builder.Services.AddScoped<IImageService, ImageService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();
