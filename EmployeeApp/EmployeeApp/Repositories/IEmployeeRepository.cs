using EmployeeApp.Models;

namespace EmployeeApp.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        void Add(Employee emp);
    }
}
