using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Domain.Entities;

namespace WebAppLab.WebRazor.Pages.Employees
{
    public class DetailsModel : PageModel
    {
        private readonly IEmployeeRepository _repository;

        public DetailsModel(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Employee? Employee { get; private set; }

        public void OnGet(int id)
        {
            Employee = _repository.GetEmployee(id);
        }
    }
}
