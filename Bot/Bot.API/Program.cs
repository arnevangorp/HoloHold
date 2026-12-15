using Bot.API.AdaptiveCardBuilders;
using Bot.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();

// Laat de React-chat (andere poort) de bot aanroepen
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddCardVaultChatbot();
builder.Services.AddSingleton<AdaptiveCardService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS moet vóór UseAuthorization staan
app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
