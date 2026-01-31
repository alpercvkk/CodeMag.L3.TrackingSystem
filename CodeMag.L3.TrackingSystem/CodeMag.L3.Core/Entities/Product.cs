using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string GTIN { get; set; }  //  Global Trade Item Number (14 haneli olacak)
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }


        public ICollection<WorkOrder> WorkOrders { get; set; }


    }
}
