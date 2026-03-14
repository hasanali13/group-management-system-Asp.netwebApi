using MediatR;

namespace GroupBooking.Application.UmrahPackages.Commands.UpdateUmrahPackage;

public class UpdateUmrahPackageCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public string PackageType { get; set; } = string.Empty;
    public int Duration { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public string MeccaHotel { get; set; } = string.Empty;
    public string MedinaHotel { get; set; } = string.Empty;
    public DateOnly DepartureDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public string PackageDescription { get; set; } = string.Empty;
}
