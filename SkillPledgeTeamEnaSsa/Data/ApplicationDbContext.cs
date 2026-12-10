using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamEnaSsa.Models;

namespace SkillPledgeTeamEnaSsa.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Pledge> Pledges => Set<Pledge>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Project>(e =>
            {
                // Enum is stored as text
                e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

                e.HasOne(p => p.Owner).WithMany().HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasMany(p => p.SkillsNeeded).WithMany(s => s.Projects)
                    .UsingEntity(j => j.ToTable("ProjectSkills"));

                // Deleting a project deletes its pledges
                e.HasMany(p => p.Pledges).WithOne(pl => pl.Project).HasForeignKey(pl => pl.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Skill>().HasIndex(s => s.Name).IsUnique();

            builder.Entity<Pledge>(e =>
            {
                e.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(p => p.Skill).WithMany().HasForeignKey(p => p.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
