using WebAppLab.Domain.Entities;

namespace WebAppLab.Application.Common.Interfaces;

public interface IEmployeeRepository
{
    IEnumerable<Employee> GetAllEmployees();
    Employee? GetEmployee(int id);
    Employee? UpdateEmployee(Employee updatedEmployee);
    Employee Add(Employee newEmployee);
    Employee? Delete(int id);
}
