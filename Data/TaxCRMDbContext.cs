using Microsoft.EntityFrameworkCore;
using TaxCRM.Models;

namespace TaxCRM.Data
{
    public class TaxCRMDbContext : DbContext
    {
        public TaxCRMDbContext(DbContextOptions<TaxCRMDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<TaxReturn> TaxReturns { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Client configuration
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SSN).HasMaxLength(9);
                entity.Property(e => e.EIN).HasMaxLength(9);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // TaxReturn configuration
            modelBuilder.Entity<TaxReturn>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Client)
                      .WithMany(c => c.TaxReturns)
                      .HasForeignKey(e => e.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Document configuration
            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.TaxReturn)
                      .WithMany(tr => tr.Documents)
                      .HasForeignKey(e => e.TaxReturnId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Note configuration
            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne<Client>()
                      .WithMany(c => c.Notes)
                      .HasForeignKey(e => e.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed a sample client
            modelBuilder.Entity<Client>().HasData(
                new Client
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@example.com",
                    Phone = "555-123-4567",
                    Address = "123 Main St",
                    City = "Anytown",
                    State = "NY",
                    ZipCode = "12345",
                    SSN = "123456789",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed a sample tax return
            modelBuilder.Entity<TaxReturn>().HasData(
                new TaxReturn
                {
                    Id = 1,
                    ClientId = 1,
                    TaxYear = 2023,
                    ReturnType = TaxReturnType.Individual1040,
                    Status = TaxReturnStatus.InProgress,
                    ExpectedCompletionDate = DateTime.Now.AddDays(30),
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
