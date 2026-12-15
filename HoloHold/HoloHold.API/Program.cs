using HoloHold.Infrastructure.DbContexts;
using HoloHold.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// External API: TCGdex (card images)
builder.Services.AddHttpClient<ITcgDexService, TcgDexService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["TcgDexSettings:BaseURL"]);
});

builder.Services.AddScoped<ICardRepository, CardRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

builder.Services.AddDbContext<CardDbContext>(DbContextOptions =>
    DbContextOptions.UseSqlServer(
        builder.Configuration["ConnectionStrings:CardDBConnectionString"], sql =>
        {
            sql.MigrationsAssembly(typeof(CardDbContext).Assembly.FullName);
        }));

builder.Services.AddAutoMapper(
    cfg => cfg.LicenseKey = builder.Configuration["AutoMapperKey"],
    AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
       builder.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS has to come before UseAuthorization
app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
