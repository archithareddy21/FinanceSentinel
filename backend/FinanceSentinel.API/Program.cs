using FinanceSentinel.Core.Interfaces;
using FinanceSentinel.Application.Services;
using FinanceSentinel.Infrastructure.Persistence;
using FinanceSentinel.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseSqlite("Data Source=finance.db"));

builder.Services.AddScoped<FinanceSentinel.Core.Interfaces.ITransactionRepository, FinanceSentinel.Infrastructure.Repositories.TransactionRepository>();
builder.Services.AddSingleton<FinanceSentinel.Core.Interfaces.IForecastService, ForecastService>();
builder.Services.AddSingleton<FinanceSentinel.Core.Interfaces.IAnomalyDetector, AnomalyDetector>();

builder.Services.AddCors(o => o.AddPolicy("default", policy =>
{
    policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
}));

var app = builder.Build();
app.UseCors("default");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { status = "running" }));
app.Run();
