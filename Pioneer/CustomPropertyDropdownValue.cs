using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class CustomPropertyDropdownValue
    {
        public int Id { get; set; }
        public string Value { get; set; }

        public int CustomPropertyId { get; set; }
        public CustomProperty CustomProperty { get; set; }
    }
}
