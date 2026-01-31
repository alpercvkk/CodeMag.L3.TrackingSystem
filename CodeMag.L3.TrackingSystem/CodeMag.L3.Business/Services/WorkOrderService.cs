using CodeMag.L3.Business.Interfaces;
using CodeMag.L3.Core.Entities;
using CodeMag.L3.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Business.Services
{
    public class WorkOrderService : IWorkOrderService
    {
        private readonly IGenericRepository<WorkOrder> _workOrderRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<SerialNumber> _serialNumberRepo;

        public WorkOrderService(IGenericRepository<WorkOrder> workOrderRepo, IGenericRepository<Product> productRepo, IGenericRepository<SerialNumber> serialNumberRepo)
        {
            _workOrderRepo = workOrderRepo;
            _productRepo = productRepo;
            _serialNumberRepo = serialNumberRepo;
        }


        public async Task CreateWorkOrderWithSerialsAsync(WorkOrder workOrder)
        {
            var product = await _productRepo.GetByIdAsync(workOrder.ProductId);

            workOrder.CreatedDate = DateTime.Now;
            workOrder.Status = "Tamamlandı";
            workOrder.SerialNumbers = new List<SerialNumber>();

            for (int i = 0; i < workOrder.ProductionQuantity; i++)
            {

                long currentSerial = workOrder.StartSerialNumber + i;

                // GS1-128 Formatı: (01)GTIN(17)YYMMDD(10)LOT(21)SN

                string gs1Barcode = $"(01){product.GTIN}(17){workOrder.ExpiryDate:yyMMdd}(10){workOrder.LotNo}(21){currentSerial}";

                workOrder.SerialNumbers.Add(new SerialNumber
                {
                    SN = currentSerial.ToString(),
                    FullGS1Code = gs1Barcode,
                    WorkOrderId = workOrder.Id
                });
            }

            await _workOrderRepo.AddAsync(workOrder);
            await _workOrderRepo.SaveAsync();
        }

        public async Task<WorkOrder?> GetWorkOrderDetailAsync(int id)
        {
            return await _workOrderRepo.GetQueryable()
                .Include(x => x.SerialNumbers) // Seri Numarası
                .Include(x => x.Product)       // Ürün
                    .ThenInclude(p => p.Customer) // Ürüne Bağlı Müşteri 
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Koli/SSCC Oluşturma

        private string GenerateSSCC(string productGtin)
        {
            // GTIN kısmından firmanın ön ekini alıyorum.
            string companyPrefix = productGtin.Substring(0, 8);

            // 18 haneye tamamlayacak seri numarasını üretiyor.
            Random res = new Random();
            string serialReference = res.Next(100000000, 999999999).ToString();

            return "00" + companyPrefix + serialReference; 
        }

        public async Task CreateAggregationAsync(int workOrderId, int boxSize)
        {
            var serials = await _serialNumberRepo.GetQueryable()
                .Where(x => x.WorkOrderId == workOrderId && x.SSCC == null)
                .ToListAsync();

     
            for (int i = 0; i < serials.Count; i += boxSize)
            {
                string newSSCC = GenerateSSCC(serials.First().FullGS1Code);
                var boxItems = serials.Skip(i).Take(boxSize).ToList();

                foreach (var item in boxItems)
                {
                    item.SSCC = newSSCC; 
                }
            }

            await _serialNumberRepo.SaveAsync(); 
        }


        public async Task CreatePalletAggregationAsync(int workOrderId)
        {
            // Aynı iş emrine ait tüm barkodları çekiyoruz.
            var serials = await _serialNumberRepo.GetQueryable()
                .Where(x => x.WorkOrderId == workOrderId)
                .ToListAsync();

      
            string palletSSCC = "00100" + GenerateSSCC(serials.First().FullGS1Code).Substring(5);

            foreach (var item in serials)
            {
                item.ParentSSCC = palletSSCC; // Tüm ürünlerin palet kodunu set ediyoruz.
            }

            await _serialNumberRepo.SaveAsync();
        }

    }
}
