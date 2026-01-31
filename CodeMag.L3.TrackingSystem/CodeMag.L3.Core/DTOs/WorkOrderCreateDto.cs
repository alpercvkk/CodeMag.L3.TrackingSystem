using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.DTOs
{
    public class WorkOrderCreateDto
    {
        public int ProductId { get; set; }
        public int ProductionQuantity { get; set; }
        public string LotNo { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int StartSerialNumber { get; set; }

    }
}
