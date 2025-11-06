using Microsoft.EntityFrameworkCore;

namespace ModernQuizApp
{
    public class QuizDbContext : DbContext
    {
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<QuizSession> QuizSessions { get; set; }
        public DbSet<Answer> Answers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

          
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Questions)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.CategoryId);
            });

        
            modelBuilder.Entity<Player>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.FirstName, e.LastName });
            });

           
            modelBuilder.Entity<QuizSession>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Player)
                    .WithMany(p => p.QuizSessions)
                    .HasForeignKey(e => e.PlayerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.QuizSessions)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.PlayerId);
                entity.HasIndex(e => e.CategoryId);
                entity.HasIndex(e => e.CompletedAt);
            });

          
            modelBuilder.Entity<Answer>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.QuizSession)
                    .WithMany(qs => qs.Answers)
                    .HasForeignKey(e => e.QuizSessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.QuizSessionId);
            });
        }
    }
}