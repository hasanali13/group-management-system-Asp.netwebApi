using GroupBooking.Domain.Common;
using GroupBooking.Domain.Enums;

namespace GroupBooking.Domain.Entities;

public class Assessment : BaseEntity
{
    public string PilgrimName { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public AssessmentStatus Status { get; set; } = AssessmentStatus.Pending;
    public bool MedicalClearance { get; set; }
    public bool DocumentsComplete { get; set; }
    public string Assessor { get; set; } = string.Empty;
}
