using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Surescript.DrugDatabase.Models
{
    public class ElsevierDrugResponse
    {
        public string? GenericName { get; set; }
        public string? Strength { get; set; }
        public string? Form { get; set; }
        public string? Manufacturer { get; set; }
    }
}
