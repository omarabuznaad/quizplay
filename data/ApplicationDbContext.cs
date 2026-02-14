using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using quizplay3.Models;
using quizplay3.Models;

namespace quizplay3.Data
{
    // Use IdentityDbContext<User> so Identity tables (AspNetUsers, AspNetRoles, ...) are created
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

     
        // Your existing domain tables
        public DbSet<CodeOrderingSnippet> CodeOrderingSnippets { get; set; }
        public DbSet<DebuggingChallenge> DebuggingChallenges { get; set; }
        public DbSet<TraceOutputChallenge> TraceOutputChallenges { get; set; }

        public DbSet<UserAnswer> UserAnswerRecords { get; set; }

        // Optional: explicit DbSet for Users (IdentityDbContext already exposes Users, so this is not required)
        // public DbSet<User> Users { get; set; }
    }
}
