using Microsoft.AspNetCore.Mvc;
using EcoVision.API.DTOs.Requests;
namespace EcoVision.API.Controllers;
[ApiController]
[Route("api/v1/users")]
public sealed class UsersController:ControllerBase { [HttpGet("{id:guid}")] public IActionResult Get(Guid id)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpDelete("me")] public IActionResult DeleteMe()=>StatusCode(StatusCodes.Status501NotImplemented); }
