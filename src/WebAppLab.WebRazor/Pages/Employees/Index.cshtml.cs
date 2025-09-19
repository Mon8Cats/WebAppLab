using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Domain.Entities;

namespace WebAppLab.WebRazor.Pages.Employees;

public class IndexModel : PageModel
{
    private readonly IEmployeeRepository _repository;

    public IEnumerable<Employee> Employees { get; set; }
    public IndexModel(IEmployeeRepository repository)
    {
        _repository = repository;
    }
    public void OnGet()
    {
        Employees = _repository.GetAllEmployees();
    }
}
