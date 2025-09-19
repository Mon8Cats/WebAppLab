
using Microsoft.Identity.Client;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Domain.Entities;
using WebAppLab.Domain.Enums;
using System.Linq;

namespace WebAppLab.Infrastructure.Data.Repositories;

public class MockEmployeeRepository : IEmployeeRepository
{
    private List<Employee> _employees;
    public MockEmployeeRepository()
    {
        _employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Mary", Position = "Manager"
                , Department = Dept.HR, Email = "mary@test.com", PhotoPath="mary.png" },
            new Employee { Id = 2, Name = "John", Position = "Project Manager"
                , Department = Dept.IT, Email = "john@test.com", PhotoPath="john.png" },
            new Employee { Id = 3, Name = "Sara", Position = "QA Engineer"
                , Department = Dept.IT, Email = "sara@test.com", PhotoPath="sara.png" },
            new Employee { Id = 4, Name = "Dave", Position = "Accountant"
                , Department = Dept.Payroll,  Email = "DAVE@TEST.COM" }
        };
    }
    public IEnumerable<Employee> GetAllEmployees()
    {
        return _employees;
    }

    public Employee GetEmployee(int id)
    {
        return _employees.First(e => e.Id == id);
    }
}
