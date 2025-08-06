using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pioneer;

namespace Models
{
    public class EmployeePropertyValue
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int CustomPropertyId { get; set; }
        public CustomProperty CustomProperty { get; set; }
    }
}
