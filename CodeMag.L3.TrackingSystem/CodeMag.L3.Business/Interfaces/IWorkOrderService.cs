using CodeMag.L3.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Business.Interfaces
{
    public interface IWorkOrderService
    {
        Task CreateWorkOrderWithSerialsAsync(WorkOrder workOrder);

        Task<WorkOrder?> GetWorkOrderDetailAsync(int id);

        Task CreateAggregationAsync(int workOrderId, int boxSize);

        Task CreatePalletAggregationAsync(int workOrderId);

    }
}
