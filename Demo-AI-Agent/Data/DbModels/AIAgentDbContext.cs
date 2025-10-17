using Microsoft.EntityFrameworkCore;

namespace Demo_AI_Agent.Data.DbModels
{
    /// <summary>
    /// EF Core DbContext for the AI agent demo application.
    /// Contains Candidates and EmailHistory tables.
    /// </summary>
    public class AIAgentDbContext : DbContext
    {
        public AIAgentDbContext(DbContextOptions<AIAgentDbContext> options)
            : base(options)
        {
        }

        // DbSets representing tables in SQLite database
        public DbSet<Candidate> Candidates { get; set; } = default!;
        public DbSet<EmailHistory> EmailHistories { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Candidate>().ToTable("Candidates");
            modelBuilder.Entity<EmailHistory>().ToTable("EmailHistories");
        }
    }
}
