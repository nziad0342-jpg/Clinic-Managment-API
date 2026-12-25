using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Clinic_Managment.Contexts
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
       public DbSet<Clinic> Clinics {  get; set; }
       public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set;}
    }
}
