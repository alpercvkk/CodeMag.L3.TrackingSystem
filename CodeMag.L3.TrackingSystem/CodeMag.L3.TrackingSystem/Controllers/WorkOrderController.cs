using CodeMag.L3.Business.Interfaces;
using CodeMag.L3.Business.Services;
using CodeMag.L3.Core.DTOs;
using CodeMag.L3.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CodeMag.L3.TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOrderController : ControllerBase
    {

        private readonly IWorkOrderService _workOrderService;

        public WorkOrderController(IWorkOrderService workOrderService)
        {
            _workOrderService = workOrderService;
        }


        [HttpPost]
        public async Task<IActionResult> Create(WorkOrderCreateDto dto)
        {
          
            var workOrder = new WorkOrder
            {
                ProductId = dto.ProductId,
                ProductionQuantity = dto.ProductionQuantity,
                LotNo = dto.LotNo,
                ExpiryDate = dto.ExpiryDate,
                StartSerialNumber = dto.StartSerialNumber,
                Status = "Bekliyor"
            };

            await _workOrderService.CreateWorkOrderWithSerialsAsync(workOrder);

            return Ok("İş emri ve barkodlar başarıyla oluşturuldu.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetail(int id)
        {
            var detail = await _workOrderService.GetWorkOrderDetailAsync(id);

            if (detail == null) return NotFound("İş emri bulunamadı.");

            return Ok(detail);
        }

        [HttpPost("aggregate")]
        public async Task<IActionResult> Aggregate(int workOrderId, int boxSize)
        {
            await _workOrderService.CreateAggregationAsync(workOrderId, boxSize);
            return Ok($"{workOrderId} nolu iş emri {boxSize}'li paketler halinde kolilendi.");
        }

        [HttpPost("palletize")]
        public async Task<IActionResult> Palletize(int workOrderId)
        {
            await _workOrderService.CreatePalletAggregationAsync(workOrderId);
            return Ok("Tüm koliler tek bir palet altında toplandı.");
        }

    }
}
