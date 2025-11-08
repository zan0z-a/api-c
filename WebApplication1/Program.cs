var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddRazorPages();
var app = builder.Build();

app.MapRazorPages();
app.MapControllers();
app.Run("http://localhost:5000");