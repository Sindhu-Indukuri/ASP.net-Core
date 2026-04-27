using EmployeeApp.Models;

namespace EmployeeApp.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        static List<Employee> employees = new List<Employee>();
        public List<Employee>GetAll()
        {
            return employees;
        }
        public void Add(Employee emp)
        {
            emp.Id = employees.Count + 1;
            employees.Add(emp);
        }
    }
}
