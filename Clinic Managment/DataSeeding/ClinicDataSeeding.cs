using Clinic_Managment.Contexts;
using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinic_Managment.DataSeeding
{
    public class ClinicDataSeeding
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Clinics.AnyAsync())
            {
                var clincs = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.Clinics.AddRange(clincs);
                logger.LogInformation($"Seeded {clincs.Count} clinics");
                
            }

            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var doctors = LoadFromJson<Doctor>(filesPath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);
                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }

            if (!await dbContext.Patients.AnyAsync(ct))
            {
                var patients = LoadFromJson<Doctor>(filesPath, "patients.json");
                dbContext.Doctors.AddRange(patients);
                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {patients.Count} doctors");
            }


            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }
        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed file not found : {filePath}");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
