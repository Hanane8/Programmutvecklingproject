using Microsoft.EntityFrameworkCore;

namespace Viskanna.Db.Data
{
    /// <summary>
    /// Stub implementation of AppDbContext for CI build compatibility.
    /// In production, this should reference the actual Db-API context.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        // Stub DbSets for CI compatibility
        public DbSet<Article> articles { get; set; } = null!;
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost;Database=dummy;");
            }
        }
    }
    
    // Stub entity for CI compatibility
    public class Article
    {
        public int art_id { get; set; }
        public string artname { get; set; } = string.Empty;
        public string art_no { get; set; } = string.Empty;
    }
}
