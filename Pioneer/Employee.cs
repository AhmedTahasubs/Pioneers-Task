using System.ComponentModel.DataAnnotations;
using Models;

namespace Pioneer
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name is Required")]
        [StringLength(10,MinimumLength =3,ErrorMessage ="Name must be more than 3 chars and less than 10")]
        public string Name { get; set; }
        public ICollection<EmployeePropertyValue> PropertyValues { get; set; }

    }
}
