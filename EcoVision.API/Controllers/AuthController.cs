using Microsoft.AspNetCore.Mvc;
using EcoVision.API.DTOs.Requests;
namespace EcoVision.API.Controllers;
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController:ControllerBase { [HttpPost("register")] public IActionResult Register([FromBody] RegisterRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpPost("login")] public IActionResult Login([FromBody] LoginRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpPost("refresh")] public IActionResult Refresh()=>StatusCode(StatusCodes.Status501NotImplemented); [HttpPost("password-reset")] public IActionResult PasswordReset()=>StatusCode(StatusCodes.Status501NotImplemented); }
