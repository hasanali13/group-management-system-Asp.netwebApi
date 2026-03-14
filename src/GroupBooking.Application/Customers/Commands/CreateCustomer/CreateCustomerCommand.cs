using GroupBooking.Domain.Enums;
using MediatR;

namespace GroupBooking.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommand : IRequest<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public CustomerType CustomerType { get; set; } = CustomerType.Individual;
    public PreferredContact PreferredContact { get; set; } = PreferredContact.Email;
    public string? Notes { get; set; }
}
