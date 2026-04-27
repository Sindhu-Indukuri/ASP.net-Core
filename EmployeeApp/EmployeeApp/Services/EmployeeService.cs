using EmployeeApp.Models;
using EmployeeApp.Repositories;

namespace EmployeeApp.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        public List<Employee> GetAllEmployees()
        {
            return _repo.GetAll();
        }
        public void AddEmployee(Employee emp)
        {
            _repo.Add(emp);
        }

    }
}
