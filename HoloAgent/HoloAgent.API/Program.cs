using HoloAgent.API.AdaptiveCardHolders;
using HoloHold.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();

// The React client runs on another port
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Agent + tools (HoloHold.Core) and the Adaptive Cards
builder.Services.AddHoloHoldChatbot();
builder.Services.AddSingleton<AdaptiveCardService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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
