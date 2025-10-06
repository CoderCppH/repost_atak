using forum_akta_reposrt.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace forum_akta_reposrt.Core
{
    public class DbAppContext : DbContext
    {
        const string STRING_CONNECTION_SQLITE = "Data Source = db.db";
        public DbAppContext() {
            Database.EnsureCreated();
            SQLitePCL.Batteries.Init();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(STRING_CONNECTION_SQLITE);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           

            modelBuilder.Entity<ModelPlanTask>()
                .HasOne(p => p.Discipline)
                .WithMany(g => g.Plans)
                .HasForeignKey(p => p.IdDiscipline)
                .OnDelete(DeleteBehavior.Cascade);

            //group
            modelBuilder.Entity<ModelGroup>()
                .HasKey(g => g.Id);
            modelBuilder.Entity<ModelGroup>()
                .HasMany(g => g.Plans)
                .WithOne(p => p.Group)
                .HasForeignKey(p => p.IdGroup);

            modelBuilder.Entity<ModelGroup>().HasData(ModelGroup.Create("о-П 923/1"));
            modelBuilder.Entity<ModelGroup>().HasData(ModelGroup.Create("о-П 923/2"));
            modelBuilder.Entity<ModelGroup>().HasData(ModelGroup.Create("о-П 923/3 и о-П 1124"));
            modelBuilder.Entity<ModelGroup>().HasData(ModelGroup.Create("о-П 923/3"));
            modelBuilder.Entity<ModelGroup>().HasData(ModelGroup.Create("о-П 1124"));

            // discipline
            modelBuilder.Entity<ModelDiscipline>()
                .HasKey(d => d.Id);
            modelBuilder.Entity<ModelDiscipline>()
                .HasMany(d => d.Plans) 
                .WithOne(p => p.Discipline)
                .HasForeignKey(p => p.IdDiscipline);

            modelBuilder.Entity<ModelDiscipline>().HasData(ModelDiscipline.Create("О1.01 Разработка программных модулей 1"));
            modelBuilder.Entity<ModelDiscipline>().HasData(ModelDiscipline.Create("01.02 Поддержка и тестирование программных модулей"));

            //planTask
            modelBuilder.Entity<ModelPlanTask>()
                .HasKey(p => p.Id);
            modelBuilder.Entity<ModelPlanTask>()
                .HasOne(p => p.Group)
                .WithMany(g => g.Plans)
                .HasForeignKey(p => p.IdGroup)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public DbSet<Models.ModelPlanTask> Plans { get; set; }
        public DbSet<Models.ModelGroup> Groups { get; set; }
        public DbSet<Models.ModelDiscipline> Disciplines { get; set; }
    }
}
