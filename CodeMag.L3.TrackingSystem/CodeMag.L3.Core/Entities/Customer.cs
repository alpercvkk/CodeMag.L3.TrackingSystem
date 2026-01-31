using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string GLN { get; set; }  //  GLN => Global Location Number (GS1 Standardı olarak geçiyor.)
        public string Description { get; set; }

        public ICollection<Product> Products { get; set; }

    }
}
