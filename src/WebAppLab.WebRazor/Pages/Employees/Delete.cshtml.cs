using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Domain.Entities;

namespace WebAppLab.WebRazor.Pages.Employees
{ 
    public class DeleteModel : PageModel
    {
        private readonly IEmployeeRepository _repository;

        public DeleteModel(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Employee? Employee { get; set; }
        public IActionResult OnGet(int id)
        {
            Employee = _repository.GetEmployee(id);

            if (Employee == null)
            {
                return RedirectToPage("/NotFound");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (Employee != null)
            {
                var deletedEmployee = _repository.Delete(Employee.Id);
                if (deletedEmployee == null)
                {
                    return RedirectToPage("/NotFound");
                }
            }
            return RedirectToPage("Index");
        }
    }
}
