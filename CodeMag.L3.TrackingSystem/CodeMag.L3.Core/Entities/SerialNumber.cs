using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.Entities
{
    public class SerialNumber
    {
        public int Id { get; set;  }
        public string SN { get; set; } // Benzersiz Olmalı Unutma ! 
        public string FullGS1Code { get; set; }
        public string? SSCC { get; set; } // Koli Kodu Adı 
        public string? ParentSSCC { get; set; } // Palet agregasyonu için ana bağ;
        public int WorkOrderId { get; set; }
        public WorkOrder WorkOrder { get; set; }


    }
}
