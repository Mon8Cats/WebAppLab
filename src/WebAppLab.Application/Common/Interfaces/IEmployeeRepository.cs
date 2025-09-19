using WebAppLab.Domain.Entities;

namespace WebAppLab.Application.Common.Interfaces;

public interface IEmployeeRepository
{
    IEnumerable<Employee> GetAllEmployees();
    Employee GetEmployee(int id);
}
