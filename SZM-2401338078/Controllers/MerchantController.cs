using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MerchantController : ControllerBase
{
    private readonly MerchantService _merchantService;

    public MerchantController(MerchantService merchantService)
    {
        _merchantService = merchantService;
    }

    /// <summary>
    /// 分页查询商户流水
    /// </summary>
    [HttpGet("flows")]
    public IActionResult GetFlows(
        [FromQuery] int merchantId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        var (flows, totalCount) = _merchantService.GetMerchantFlows(
            merchantId, startDate, endDate, pageIndex, pageSize);
        return Ok(new { 
            totalCount, 
            pageIndex, 
            pageSize, 
            data = flows 
        });
    }

    /// <summary>
    /// 导出流水为Excel
    /// </summary>
    [HttpGet("flows/export")]
    public IActionResult ExportFlows(
        [FromQuery] int merchantId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        try
        {
            // 查询所有数据（不分页）
            var (flows, _) = _merchantService.GetMerchantFlows(merchantId, startDate, endDate, 1, int.MaxValue);
            var excelBytes = _merchantService.ExportFlowsToExcel(flows);
            
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"商户{merchantId}_{startDate:yyyyMMdd}-{endDate:yyyyMMdd}流水.xlsx");
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "导出失败", error = ex.Message });
        }
    }
}