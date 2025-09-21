
using Microsoft.Identity.Client;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Domain.Entities;
using WebAppLab.Domain.Enums;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace WebAppLab.Infrastructure.Data.Repositories;

public class MockEmployeeRepository : IEmployeeRepository
{
    private List<Employee> _employees;
    private readonly string _filePath = "employees.json";

    public MockEmployeeRepository()
    {
        if (File.Exists(_filePath))
        {
            var jsonString = File.ReadAllText(_filePath);
            _employees = JsonSerializer.Deserialize<List<Employee>>(jsonString) ?? new List<Employee>();
        }
        else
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
            SaveChanges();
        }
    }

    private void SaveChanges()
    {
        var jsonString = JsonSerializer.Serialize(_employees, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, jsonString);
    }

    public IEnumerable<Employee> GetAllEmployees()
    {
        return _employees;
    }

    public Employee? GetEmployee(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee? UpdateEmployee(Employee updatedEmployee)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == updatedEmployee.Id);

        if (employee != null)
        {
            employee.Name = updatedEmployee.Name;
            employee.Position = updatedEmployee.Position;
            employee.Department = updatedEmployee.Department;
            employee.Email = updatedEmployee.Email;
            employee.PhotoPath = updatedEmployee.PhotoPath;

            SaveChanges();
        }
        return employee;
    }

    public Employee Add(Employee newEmployee)
    {
        newEmployee.Id = _employees.Max(e => e.Id) + 1;
        _employees.Add(newEmployee);
        SaveChanges();
        return newEmployee;
    }

    public Employee? Delete(int id)
    {
        var employeeToDelete = _employees.FirstOrDefault(e => e.Id == id);
        if(employeeToDelete != null)
        {
            _employees.Remove(employeeToDelete);
            SaveChanges();
        }

        return employeeToDelete;
    }
}
