using Microsoft.AspNetCore.Mvc;
using EcoVision.API.DTOs.Requests;
namespace EcoVision.API.Controllers;
[ApiController]
[Route("api/v1/dashboard")]
public sealed class DashboardController:ControllerBase { [HttpGet("summary")] public IActionResult Summary()=>StatusCode(StatusCodes.Status501NotImplemented); }
