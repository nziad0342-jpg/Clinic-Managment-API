namespace Clinic_Managment.Entities
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Title { get; set; } = default!;
        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = default!;
    }
}
