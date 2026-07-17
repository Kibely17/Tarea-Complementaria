using Microsoft.EntityFrameworkCore;
using PatientRegistry.Data.Entities;

namespace PatientRegistry.Data;

public class DataContext : DbContext
{
    public DbSet<Patient> Patients { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=PatientRegistry;Integrated Security=True;TrustServerCertificate=True;");
    }
}
