namespace EcoVision.API.DTOs.Students;

public record StudentRegisterRequest(string Name, string Email, string Password, string ConfirmPassword);
