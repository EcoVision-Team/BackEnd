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
app.Run();
