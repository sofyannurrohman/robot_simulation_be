using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WasteRobotOrchestrator.Domain.Entities;

namespace WasteRobotOrchestrator.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<RobotOperation> RobotOperations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RobotOperation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RobotId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ImageName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Classification).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PrimaryAction).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Message).HasMaxLength(500);
                
                // Store ActionSequence as JSON array in PostgreSQL
                entity.Property(e => e.ActionSequence)
                    .HasColumnType("jsonb")
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null));
            });
        }
    }
}