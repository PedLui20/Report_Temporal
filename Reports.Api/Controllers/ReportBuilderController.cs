using BC.Reports.Core.Input;
using BC.Reports.Core.Contracts;
using Microsoft.AspNetCore.Mvc;
using BC.Reports.Core.Domain;

namespace Reports.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ReportBuilderController : ControllerBase
{   public IReportBuilderService _reportBuilderService { get; }

    public ReportBuilderController(IReportBuilderService reportBuilderService)
    {        
        _reportBuilderService = reportBuilderService;
    }


    [HttpPost()]
    public async Task<IActionResult> Build([FromBody] ReportRequest reportRequest)
    {
        var result = await _reportBuilderService.BuildReportAsync(reportRequest);
        return Ok(result.ToBase64());
    }

    /// <summary>
    /// common input endpoint for build reports
    /// </summary>
    /// <returns></returns>
    [HttpPost("build")]
    public async Task<IActionResult> BuildReport([FromBody] ReportRequest reportRequest)
    {
        var result = await _reportBuilderService.BuildReportAsync(reportRequest);
        return Ok(result.ToBase64());
    }


    /*[HttpPost("show")]
    public async Task<IActionResult> BuildAndShow([FromBody] ReportRequest reportRequest)
    {
        var result = await _reportBuilderService.BuildReportAsync(reportRequest);
        return File(result.Content.Content, result.Content.MimeType, result.Content.Name);
    }*/
    [HttpPost("show")]
    public async Task<IActionResult> BuildAndShow([FromBody] ReportRequest reportRequest)
    {
        var result = await _reportBuilderService.BuildReportAsync(reportRequest);

        if (result == null || result.Content == null)
            return BadRequest("No se pudo generar el reporte. Revisa el nombre del reporte y los parámetros.");

        return File(result.Content.Content, result.Content.MimeType, result.Content.Name);
    }


    [HttpGet("{stateId}/build")]
    public async Task<IActionResult> BuildByStateId(Guid stateId)
    {
        var result = await _reportBuilderService.BuildReportAsync(stateId);
        return Ok(result);
    }

    [HttpGet("{stateId}/show")]
    public async Task<IActionResult> ShowByStateId(Guid stateId)
    {
        var result = await _reportBuilderService.BuildReportAsync(stateId);
        return File(result.Content.Content, result.Content.MimeType);
    }

    [HttpGet("{stateId}/download")]
    public async Task<IActionResult> DownloadByStateId(Guid stateId)
    {
        var result = await _reportBuilderService.BuildReportAsync(stateId);
        return File(result.Content.Content, result.Content.MimeType, result.Content.Name);
    }

    [HttpPost("{stateId}/sendbyemail")]
    public async Task<IActionResult> SendByEmail([FromRoute] Guid stateId, [FromBody] EmailDestination destination)
    {
        var result = await _reportBuilderService.SendByEmailAsync(stateId, destination);
        return Ok(result);
    }

    [HttpPost("CRM")]
    public async Task<IActionResult> CRMReport([FromBody] ReportRequest reportRequest)
    {
        var result = await _reportBuilderService.BuildReportAsync(reportRequest);
        return Ok(result.ToBase64());
    }





}
