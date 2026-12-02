using EcoVision.DAL.Context;
using EcoVision.DAL.Interfaces;
using EcoVision.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace EcoVision.DAL;
public static class DependencyRegistration { public static IServiceCollection AddEcoVisionDal(this IServiceCollection services,IConfiguration configuration) { services.AddDbContext<EcoVisionDbContext>(o=>o.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))); services.AddScoped<IUnitOfWork,EcoVision.DAL.UnitOfWork.UnitOfWork>(); return services; } }
