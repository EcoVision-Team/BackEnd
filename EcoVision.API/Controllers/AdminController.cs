using Microsoft.AspNetCore.Mvc;
using EcoVision.API.DTOs.Requests;
namespace EcoVision.API.Controllers;
[ApiController]
[Route("api/v1/admin")]
public sealed class AdminController:ControllerBase { [HttpPost("scope2/daily-readings")] public IActionResult Daily([FromBody] DailyMeterReadingRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpPost("scope2/monthly-bills")] public IActionResult Monthly([FromBody] MonthlyUtilityBillRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpPost("emission-factors")] public IActionResult CreateEmissionFactor([FromBody] EmissionFactorRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpPut("emission-factors/{id:guid}")] public IActionResult UpdateEmissionFactor(Guid id,[FromBody] EmissionFactorRequest request)=>StatusCode(StatusCodes.Status501NotImplemented); [HttpGet("analytics")] public IActionResult Analytics()=>StatusCode(StatusCodes.Status501NotImplemented); }
