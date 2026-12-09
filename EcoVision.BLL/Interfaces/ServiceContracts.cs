namespace EcoVision.BLL.Interfaces;
public interface IAuthService { Task<object> RegisterAsync(object request,CancellationToken ct=default); Task<object> LoginAsync(object request,CancellationToken ct=default); Task RevokeSessionsAsync(Guid userId,CancellationToken ct=default); }
public interface IUserService { Task<object?> GetByIdAsync(Guid id,CancellationToken ct=default); Task PurgePiiAsync(Guid id,CancellationToken ct=default); }
public interface ISubmissionService { Task<object> SubmitAsync(object request,CancellationToken ct=default); }
public interface IDashboardService { Task<object> GetSummaryAsync(Guid userId,CancellationToken ct=default); }
public interface IAdminScope2Service { Task<object> RecordDailyAsync(object request,CancellationToken ct=default); Task<object> RecordMonthlyAsync(object request,CancellationToken ct=default); }
public interface IAdminAnalyticsService { Task<object> GetAnalyticsAsync(CancellationToken ct=default); }
public interface IAiApiClient { Task<string> AnalyzeAsync(Stream media,string contentType,CancellationToken ct=default); }
public interface ICarbonCalculationEngine { decimal Scope2Daily(decimal meterDeltaKwh,decimal emissionFactor); decimal Scope2MonthlyDailyAverage(decimal monthlyKwh,int days,decimal emissionFactor); decimal Eui(decimal kgCo2e,decimal floorAreaM2); decimal OccupantIntensity(decimal kgCo2e,int occupants); decimal Scope3Activity(decimal quantity,decimal factor); decimal Food(decimal factor,decimal portionMultiplier); decimal Appliance(decimal powerKw,decimal hours,decimal factor,int occupants=1); }
