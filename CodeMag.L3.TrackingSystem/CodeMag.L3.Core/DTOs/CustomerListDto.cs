using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Core.DTOs
{
    public class CustomerListDto
    {
        public int  Id { get; set;  }
        public string Name { get; set; }
        public string GLN { get; set; }
        public string Description { get; set; }
    }
}
