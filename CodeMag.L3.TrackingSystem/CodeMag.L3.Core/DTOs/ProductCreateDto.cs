using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public string GTIN { get; set; }
        public int CustomerId { get; set; }

    }
}
