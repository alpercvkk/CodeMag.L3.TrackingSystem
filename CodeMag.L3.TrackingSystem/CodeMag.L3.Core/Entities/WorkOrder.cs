using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.Entities
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public int ProductionQuantity { get; set; }
        public string LotNo { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int StartSerialNumber { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }



        public ICollection<SerialNumber> SerialNumbers { get; set; }





    }
}
