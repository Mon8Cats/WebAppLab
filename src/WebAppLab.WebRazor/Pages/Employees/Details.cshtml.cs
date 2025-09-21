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

        public IActionResult OnGet(int id)
        {
            Employee = _repository.GetEmployee(id);

            if (Employee == null)
            {
                return RedirectToPage("/NotFound");
            }

            return Page();
        }

        /*
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public void OnGet()
        {
            Employee = _repository.GetEmployee(Id);
        }
        */
    }
}
