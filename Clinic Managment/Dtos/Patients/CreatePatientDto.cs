using Clinic_Managment.Entities.Enums;

namespace Clinic_Managment.Dtos.Patients
{
    public class CreatePatientDto
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
