using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppLab.Application.Common.Interfaces;
using WebAppLab.Domain.Entities;

namespace WebAppLab.WebRazor.Pages.Employees
{
    public class EditModel : PageModel
    {
        private readonly IEmployeeRepository _repository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EditModel(IEmployeeRepository repository, IWebHostEnvironment webHostEnvironment)
        {
            _repository = repository;
            _webHostEnvironment = webHostEnvironment;
        }
        public Employee? Employee { get; private set; }
        [BindProperty]
        public IFormFile? Photo { get; set; }
        //[BindProperty]
        //public bool Notify { get; set; }
        //[BindProperty]
        //public string Message { get; set; }
        public IActionResult OnGet(int id)
        {
            Employee = _repository.GetEmployee(id);

            if (Employee == null)
            {
                return RedirectToPage("/NotFound");
            }

            return Page();
        }

        public IActionResult OnPost(Employee employee)
        {


            if (ModelState.IsValid)
            {
                if(Photo != null)
                {
                    if(employee.PhotoPath != null)
                    {
                        //var filePath = Path.Combine("wwwroot", "images", employee.PhotoPath);
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", employee.PhotoPath);
                        System.IO.File.Delete(filePath);

                    }

                    employee.PhotoPath = ProcessUploadedFile();
                }

                var updatedEmployee = _repository.UpdateEmployee(employee);
                if (updatedEmployee == null)
                {
                    return RedirectToPage("/NotFound");
                }
                return RedirectToPage("Index");
            }
            return Page();
        }

        /*
        public void OnPostNotify(int id)
        {
            if(Notify)
            {
                Message = "Thank you for turning on notification";
            }
            else
            {
                Message = "You have turned off email notification";
            }
        }
        */


        private string ProcessUploadedFile()
        {
            string uniqueFileName = null;
            if (Photo != null)
            {
                //var uploadsFolder = Path.Combine("wwwroot", "images");
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + Photo.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    Photo.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }
    }
}
