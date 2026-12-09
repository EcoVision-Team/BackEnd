using EcoVision.DAL.Context;
using EcoVision.DAL.Interfaces;
using EcoVision.DAL.Repositories;
using EcoVision.Models.Entities;
namespace EcoVision.DAL.UnitOfWork;
public sealed class UnitOfWork(EcoVisionDbContext db):IUnitOfWork { public IRepository<User> Users=>new Repository<User>(db); public IRepository<AuthToken> AuthTokens=>new Repository<AuthToken>(db); public IRepository<EmissionFactor> EmissionFactors=>new Repository<EmissionFactor>(db); public IRepository<MediaSubmission> MediaSubmissions=>new Repository<MediaSubmission>(db); public IRepository<DetectedActivity> DetectedActivities=>new Repository<DetectedActivity>(db); public IRepository<CarbonCalculation> CarbonCalculations=>new Repository<CarbonCalculation>(db); public IRepository<DailyMeterReading> DailyMeterReadings=>new Repository<DailyMeterReading>(db); public IRepository<MonthlyUtilityBill> MonthlyUtilityBills=>new Repository<MonthlyUtilityBill>(db); public IRepository<AuditLog> AuditLogs=>new Repository<AuditLog>(db); public Task<int> SaveChangesAsync(CancellationToken ct=default)=>db.SaveChangesAsync(ct); }
