using AutoMapper;
using Clinic_Managment.Dtos.Clincs;
using Clinic_Managment.Entities;

namespace Clinic_Managment.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapClinic();
        }
        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
    }
}
