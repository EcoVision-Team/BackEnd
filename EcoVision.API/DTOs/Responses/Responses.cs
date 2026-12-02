namespace EcoVision.API.DTOs.Responses;
public sealed record UserResponse(Guid Id,string FullName,string Email,string City,string Role,bool EmailVerified);
public sealed record AuthResponse(string AccessToken,DateTimeOffset ExpiresAt,string RefreshToken);
public sealed record ErrorResponse(string Code,string Message,string? TraceId=null);
public sealed record SubmissionResponse(Guid Id,Guid ClientRequestId,string Status,decimal? KgCo2e);
public sealed record CarbonSummaryResponse(decimal TotalKgCo2e,decimal DailyBudgetKg,decimal Eui,decimal OccupantIntensity);
