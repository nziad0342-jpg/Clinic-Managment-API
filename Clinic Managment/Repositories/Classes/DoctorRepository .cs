using Clinic_Managment.Contexts;
using Clinic_Managment.Entities;
using Clinic_Managment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Managment.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ClinicDbContext _dbcontext;

        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
            _dbcontext = dbContext;
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Doctors.AsNoTracking()
                                           .Include(d => d.Clinic)
                                           .ToListAsync(ct);
                                            
                                           
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Doctors.AsNoTracking()
                                         .Include(d => d.Clinic)
                                         .FirstOrDefaultAsync(d => d.Id == id, ct);
        }
    
    }
}
