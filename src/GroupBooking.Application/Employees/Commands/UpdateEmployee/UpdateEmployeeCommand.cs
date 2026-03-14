using GroupBooking.Domain.Enums;
using MediatR;

namespace GroupBooking.Application.Employees.Commands.UpdateEmployee;

public class UpdateEmployeeCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateOnly HireDate { get; set; }
    public EmployeeStatus Status { get; set; }
    public string Manager { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
}
