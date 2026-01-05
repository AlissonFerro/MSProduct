using Microsoft.EntityFrameworkCore;
using MSProdutos.Data;
using MSProdutos.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddControllers();
builder.Services.AddScoped<ProdutoService>();

var app = builder.Build();
app.MapControllers();
app.Run();
