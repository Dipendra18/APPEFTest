using Microsoft.EntityFrameworkCore;
using APPEFTest.Models;
using APPEFTest.Repository;

namespace APPEFTest.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        // Implement the methods from IEmployeeRepository
        public Task<Employee> AddEmployeeAsync(Employee employee)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteEmployeeAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            //eager loading
            //  var employees = await _context.Employees.Include(e => e.Department).ToListAsync();
            //lazy loading
            //var employees = await _context.Employees.ToListAsync();
            //foreach (var employee in employees)
            //{
            //    // Access the Department property to trigger lazy loading
            //    var department = employee.Department;
            //}
            //explicit loading
            var employee = await _context.Employees.Where(e => e.DepartmentId == 1).FirstOrDefaultAsync();
            await _context.Entry(employee).Reference(e => e.Department).LoadAsync();
            var employees = new List<Employee> { employee };
            return employees;
        }

        public Task<Employee> GetEmployeeByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
