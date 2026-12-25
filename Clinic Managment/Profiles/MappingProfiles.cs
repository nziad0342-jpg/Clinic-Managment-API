using AutoMapper;
using Clinic_Managment.Dtos.Clincs;
using Clinic_Managment.Dtos.Doctors;
using Clinic_Managment.Dtos.Patients;
using Clinic_Managment.Entities;

namespace Clinic_Managment.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapClinic();
            MapDoctor();
            MapPatient();
        }
        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>();   
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }
    }
}
