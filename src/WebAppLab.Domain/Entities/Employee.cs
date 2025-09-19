using WebAppLab.Domain.Enums;

namespace WebAppLab.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    //public string FirstName { get; set; } = string.Empty;
    //public string LastName { get; set; } = string.Empty;
    //public string Email { get; set; } = string.Empty;
    //public string Phone { get; set; }
    //public string PostalCode { get; set; }
    //public string Country { get; set; }
    public string? PhotoPath { get; set; }
    public Dept? Department { get; set; }
    public string Position { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
