using FitTrackerBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitTrackerBackend.Infrastructure.Persistence
{
    public class FitTrackDbContext : DbContext
    {
        public FitTrackDbContext(DbContextOptions<FitTrackDbContext> options)
            : base(options)
        {
        }

        public DbSet<UsersModel> Users { get; set; }
        public DbSet<WeightEntriesModel> WeightEntries { get; set; }
        public DbSet<DailyCaloriesModel> DailyCalories { get; set; }
        public DbSet<ExerciseEntriesModel> ExerciseEntries { get; set; }
        public DbSet<FoodEntriesModel> FoodEntries { get; set; }
        public DbSet<PasswordResetTokensModel> PasswordResetTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relationships
            modelBuilder.Entity<WeightEntriesModel>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FoodEntriesModel>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DailyCaloriesModel>()
                .HasOne(dc => dc.User)
                .WithMany()
                .HasForeignKey(dc => dc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExerciseEntriesModel>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PasswordResetTokensModel>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enum conversions
            modelBuilder.Entity<UsersModel>()
                .Property(u => u.Gender)
                .HasConversion<int>();

            modelBuilder.Entity<UsersModel>()
                .Property(u => u.ActivityLevel)
                .HasConversion<int>();

            modelBuilder.Entity<UsersModel>()
                .Property(u => u.Goal)
                .HasConversion<int>();

            // DateOnly Mapping
            modelBuilder.Entity<DailyCaloriesModel>()
                .Property(d => d.Date)
                .HasColumnType("date");

            // Constraints: One Daily summary per user per date
            modelBuilder.Entity<DailyCaloriesModel>()
                .HasIndex(d => new { d.UserId, d.Date })
                .IsUnique();

            modelBuilder.Entity<PasswordResetTokensModel>()
                .HasIndex(p => p.Token)
                .IsUnique();

            // Adding Precision to decimal columns
            modelBuilder.Entity<FoodEntriesModel>()
                .Property(f => f.Protein)
                .HasPrecision(6, 2);

            modelBuilder.Entity<FoodEntriesModel>()
                .Property(f => f.Carbs)
                .HasPrecision(6, 2);

            modelBuilder.Entity<FoodEntriesModel>()
                .Property(f => f.Fat)
                .HasPrecision(6, 2);

            modelBuilder.Entity<FoodEntriesModel>()
                .Property(f => f.Quantity)
                .HasPrecision(8, 2);

            modelBuilder.Entity<WeightEntriesModel>()
                .Property(w => w.WeightKg)
                .HasPrecision(5, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
