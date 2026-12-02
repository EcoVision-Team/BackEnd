using Microsoft.AspNetCore.Mvc;
using EcoVision.API.DTOs.Requests;
namespace EcoVision.API.Controllers;
[ApiController]
[Route("api/v1/internal/facility-cameras")]
public sealed class InternalFacilityCameraController:ControllerBase { [HttpPost("frames")] public IActionResult Ingest([FromBody] InternalFacilityCameraFrameRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); }
