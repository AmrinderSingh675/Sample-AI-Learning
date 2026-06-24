using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
namespace Sample_AI_Learning
{
   

    public class AppDbContext : DbContext
    {
        public DbSet<Document> Documents { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("vector");

            modelBuilder.Entity<Document>(entity =>
            {
                entity.ToTable("documents");

                entity.Property(x => x.embedding)
                      .HasColumnType("vector(768)");
            });
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.HasPostgresExtension("vector");

        //    modelBuilder.Entity<Document>(entity =>
        //    {
        //        entity.ToTable("documents");

        //        entity.Property(x => x.Embedding)
        //              .HasColumnType("vector(768)");
        //    });
        //}
    }
}
