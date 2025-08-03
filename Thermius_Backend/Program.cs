
var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ThermiusDatabaseSettings>(
    builder.Configuration.GetSection("ThermiusDatabaseSettings"));
builder.Services.AddSingleton<DeviceService>();
builder.Services.AddControllers();
var app = builder.Build();
app.UseAuthorization();
app.MapControllers();
app.Run();
