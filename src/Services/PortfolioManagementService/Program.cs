using PortfolioManagementService.Services;
using MutualFundOrderManagement.Common;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register bulk head isolated services
builder.Services.AddSingleton<IPortfolioService, PortfolioServiceImpl>();

// Configure logging
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Configure CORS for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Configure port isolation for bulk head pattern
app.Urls.Add($"http://localhost:{Constants.ServicePorts.PortfolioManagement}");
app.Urls.Add($"https://localhost:{Constants.ServicePorts.PortfolioManagement + 1000}");

app.Run();
