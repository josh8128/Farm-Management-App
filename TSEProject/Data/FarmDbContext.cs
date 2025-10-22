using Microsoft.EntityFrameworkCore;
using TSEProject.Models;

namespace TSEProject.Data
{
    public class FarmDbContext : DbContext
    {
        public FarmDbContext(DbContextOptions<FarmDbContext> options) : base(options) { }

        public DbSet<Worker> Workers { get; set; }
        public DbSet<Field> Fields { get; set; }
        public DbSet<Crop> Crops { get; set; }
        public DbSet<Animal> Animals { get; set; }
        public DbSet<FarmTask> FarmTasks { get; set; }
        public DbSet<CompletedTask> CompletedTasks { get; set; }

        public DbSet<WorkerField> WorkerFields { get; set; } // The join table

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite primary key for WorkerField (many-to-many)
            modelBuilder.Entity<WorkerField>()
                .HasKey(wf => new { wf.WorkerId, wf.FieldId });

            modelBuilder.Entity<WorkerField>()
                .HasOne(wf => wf.Worker)
                .WithMany(w => w.WorkerFields)
                .HasForeignKey(wf => wf.WorkerId);

            modelBuilder.Entity<WorkerField>()
                .HasOne(wf => wf.Field)
                .WithMany(f => f.WorkerFields)
                .HasForeignKey(wf => wf.FieldId);
        }
    }
}
