using API.Extensions;
using Application.DTOs.ReportDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ReportsController(IReportService service) : ControllerBase
{
    private readonly IReportService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetReports([FromQuery] ReportFilter filter)
    {
        var reports = await _service.GetReportsAsync(filter);
        return this.ToActionResult(reports);
    }

    [HttpPost]
    public async Task<IActionResult> AddReport(CreateReportDto createReportDto)
    {
        var add = await _service.AddReportAsync(createReportDto);
        return this.ToActionResult(add);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> PatchReport(ChangeReportStatusDto changeReportStatusDto, int id)
    {
        var patch = await _service.PatchReportAsync(changeReportStatusDto, id);
        return this.ToActionResult(patch);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetReport(int id)
    {
        var report = await _service.GetReportAsync(id);
        return this.ToActionResult(report);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReport(int id)
    {
        var delete = await _service.DeleteReportAsync(id);
        return this.ToActionResult(delete);
    }
}
