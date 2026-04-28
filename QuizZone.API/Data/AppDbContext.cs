using Microsoft.EntityFrameworkCore;
using QuizZone.API.Models;

namespace QuizZone.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<QuizSession> Sessions => Set<QuizSession>();
    public DbSet<UserAnswer> UserAnswers => Set<UserAnswer>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<User>().HasIndex(u => u.Username).IsUnique();

        mb.Entity<Quiz>()
            .Property(q => q.Difficulty)
            .HasConversion<string>();

        mb.Entity<QuizSession>()
            .Property(s => s.Status)
            .HasConversion<string>();
    }
}
