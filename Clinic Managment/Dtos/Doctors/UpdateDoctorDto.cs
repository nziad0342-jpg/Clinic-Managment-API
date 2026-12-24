using System.ComponentModel.DataAnnotations;

namespace Clinic_Managment.Dtos.Doctors
{
    public class UpdateDoctorDto
    {

        [Required, MaxLength(100)]
        public string FullName { get; set; } = default!;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = default!;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = default!;

        [Required]
        public string? Title { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }
}
