<<<<<<< HEAD
using EcoVision.API.Extensions;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEcoVisionServices(builder.Configuration);
builder.Services.AddEcoVisionOpenApi();
builder.Services.AddEcoVisionAuthentication(builder.Configuration);
builder.Services.AddEcoVisionCors(builder.Configuration);
var app=builder.Build();
app.UseEcoVisionExceptionHandling();
app.UseHttpsRedirection();
app.UseCors("WebPortal");
app.UseAuthentication();
app.UseAuthorization();
app.UseEcoVisionApiKey();
app.MapControllers();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
=======
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

>>>>>>> a26edc58ac0b81f40a691215691281b35ca4f1ee
app.Run();
