using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class CustomProperty
    {
        public int Id { get; set; }
        //the name of the property
        public string Name { get; set; }
        // String, Int, Date, Dropdown
        public string Type { get; set; } = string.Empty;
        //to set if the property is required or not
        public bool IsRequired { get; set; }
        public ICollection<CustomPropertyDropdownValue> DropdownValues { get; set; }
        public ICollection<EmployeePropertyValue> PropertyValues { get; set; }

    }
}
