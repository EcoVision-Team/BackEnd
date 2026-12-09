using Microsoft.AspNetCore.Mvc;
using EcoVision.API.DTOs.Requests;
namespace EcoVision.API.Controllers;
[ApiController]
[Route("api/v1/submissions")]
public sealed class SubmissionsController:ControllerBase { [HttpPost] public IActionResult Create([FromForm] MediaSubmissionRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpGet("{id:guid}")] public IActionResult Get(Guid id)=>StatusCode(StatusCodes.Status501NotImplemented); }
