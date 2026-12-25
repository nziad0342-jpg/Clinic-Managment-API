using Clinic_Managment.Dtos.Patients;

namespace Clinic_Managment.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
        Task<PatientDto?> GetByIdAsync(int id,CancellationToken ct = default);
        Task<PatientDto> CreateAsync(CreatePatientDto createPatientDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatePatientDto updatePatientDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
