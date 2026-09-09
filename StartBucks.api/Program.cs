using StarBucks.Infraestructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddPercistence(builder.Configuration);

var app = builder.Build();

app.MapControllers();

app.Run();
