using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace DAL.Context
{
    public class AppDbContext : IdentityDbContext<TbUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<TbTransaction> TbTransactions { get; set; }
        public DbSet<TbCategory> TbCategories { get; set; }
        public DbSet<TbGoal> TbGoals { get; set; }
        public DbSet<TbAlert> TbAlerts { get; set; }
        public DbSet<TbInsight> TbInsights { get; set; }
        public DbSet<TbRefreshToken> TbRefreshTokens { get; set; }
        public DbSet<TbUserProfile> TbUserProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<TbGoal>()
    .Property(x => x.TargetAmount)
    .HasPrecision(18, 2);

            builder.Entity<TbGoal>()
                .Property(x => x.CurrentAmount)
                .HasPrecision(18, 2);

            builder.Entity<TbTransaction>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.Entity<TbUserProfile>()
                .Property(x => x.MonthlyIncome)
                .HasPrecision(18, 2);

            // =============================
            // Indexes
            // =============================

            builder.Entity<TbTransaction>()
                .HasIndex(t => new { t.UserId, t.TransactionDate });

            builder.Entity<TbTransaction>()
                .HasIndex(t => t.CategoryId);

            builder.Entity<TbGoal>()
                .HasIndex(g => g.UserId);

            builder.Entity<TbAlert>()
                .HasIndex(a => new { a.UserId, a.IsRead });

            // Fast token lookup — must be unique
            builder.Entity<TbRefreshToken>()
                .HasIndex(r => r.Token)
                .IsUnique();

            // =============================
            // Global Soft Delete Filter
            // =============================

            builder.Entity<TbTransaction>()
                .HasQueryFilter(x => x.CurrentState == 0);

            builder.Entity<TbCategory>()
                .HasQueryFilter(x => x.CurrentState == 0);

            builder.Entity<TbGoal>()
                .HasQueryFilter(x => x.CurrentState == 0);

            builder.Entity<TbAlert>()
                .HasQueryFilter(x => x.CurrentState == 0);

            builder.Entity<TbInsight>()
                .HasQueryFilter(x => x.CurrentState == 0);

            builder.Entity<TbUserProfile>()
                .HasQueryFilter(x => x.CurrentState == 0);

            // =============================
            // Relationships
            // =============================

            builder.Entity<TbTransaction>()
                .HasOne(t => t.User)
                .WithMany(u => u.Transactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TbGoal>()
                .HasOne(g => g.User)
                .WithMany(u => u.Goals)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // TbRefreshToken → TbUser: cascade delete (user deleted = all sessions deleted)
            builder.Entity<TbRefreshToken>()
                .HasOne(r => r.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // TbUserProfile → TbUser: 1-to-1 relationship
            builder.Entity<TbUserProfile>()
                .HasOne(up => up.User)
                .WithOne(u => u.UserProfile)
                .HasForeignKey<TbUserProfile>(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // =============================
            // Data Seeding
            // =============================

            builder.Entity<TbCategory>().HasData(
           new TbCategory { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Food & Dining", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Housing", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Transportation", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Utilities", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Entertainment", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Name = "Salary", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Shopping", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Name = "Freelance", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Bonus", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Investment", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) },
           new TbCategory { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Savings", IsDefault = true, CreatedBy = Guid.Empty, CreatedAt = new DateTime(2024, 1, 1) }
       );
        }
    }
}
