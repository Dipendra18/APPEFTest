using System.ComponentModel.DataAnnotations;
using APPEFTest.Models;

namespace APPEFTest.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int DepartmentId { get; set; }   // ✅ FK

        public virtual Department Department { get; set; }  // ✅ Navigation
    }

    public class Department
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }

}

