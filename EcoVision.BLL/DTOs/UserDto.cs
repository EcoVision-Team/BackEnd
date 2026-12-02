namespace EcoVision.BLL.DTOs;
public sealed record UserDto(Guid Id,string FullName,string Email,string City,string Role,bool EmailVerified);
