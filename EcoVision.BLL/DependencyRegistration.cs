using EcoVision.BLL.BusinessRules;
using EcoVision.BLL.Clients;
using EcoVision.BLL.Interfaces;
using EcoVision.DAL;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace EcoVision.BLL;
public static class DependencyRegistration { public static IServiceCollection AddEcoVisionBll(this IServiceCollection services,IConfiguration configuration) { services.AddEcoVisionDal(configuration); services.AddValidatorsFromAssembly(typeof(DependencyRegistration).Assembly); services.AddAutoMapper(_=>{},typeof(DependencyRegistration).Assembly); services.AddSingleton<ICarbonCalculationEngine,CarbonCalculationEngine>(); var section=configuration.GetSection("AiApiSettings"); services.AddHttpClient<IAiApiClient,AiApiClient>(client=>{client.BaseAddress=new Uri(section["BaseUrl"]??"https://localhost:8000");client.Timeout=TimeSpan.FromSeconds(section.GetValue<int?>("TimeoutSeconds")??30); var key=section["ApiKey"]; if(!string.IsNullOrWhiteSpace(key)) client.DefaultRequestHeaders.Add("X-Api-Key",key);}); return services; } }
