using EntityFramework1.Data;
using EntityFramework1.Models;

namespace EntityFramework1.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public Employee Create(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return emp;
        }

        public bool Update(int id, Employee emp)
        {
            var existing = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (existing == null) return false;

            existing.Name = emp.Name;
            existing.Salary = emp.Salary;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return false;

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return true;
        }

    }
}
