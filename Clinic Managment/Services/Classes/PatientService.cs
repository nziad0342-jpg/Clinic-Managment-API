using AutoMapper;
using Clinic_Managment.Dtos.Patients;
using Clinic_Managment.Entities;
using Clinic_Managment.Exceptions;
using Clinic_Managment.Repositories.Interfaces;
using Clinic_Managment.Services.Interfaces;

namespace Clinic_Managment.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly Repositories.Interfaces.IGenericRepository<Patient> _patientRepo;
        private readonly IMapper _mapper;

        public PatientService(IGenericRepository<Patient> patientRepo,
                              IMapper mapper)
        {
            _patientRepo = patientRepo;
            _mapper = mapper;
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto createPatientDto, CancellationToken ct = default)
        {
            if (await _patientRepo.AnyAsync(p => p.Phone == createPatientDto.Phone, ct))
                throw new ConflictException($"A Patient with phone number {createPatientDto.Phone} already exits");

            var patient = _mapper.Map<Patient>(createPatientDto);
            await _patientRepo.AddAsync(patient, ct);
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                return false;
            return await _patientRepo.DeleteAsync(patient, ct) > 0;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                return null;
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto updatePatientDto, CancellationToken ct = default)
        {
            var patient = await _patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                return false;
            if (await _patientRepo.AnyAsync(p => p.Phone == updatePatientDto.Phone && p.Id != id, ct))
                throw new ConflictException($"A Patient with phone number {updatePatientDto.Phone} already exits");
            _mapper.Map(updatePatientDto, patient);
            return await _patientRepo.UpdateAsync(patient, ct) > 0;
        }
    }
}
