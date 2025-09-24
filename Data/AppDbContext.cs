using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Laptrinhweb2.Models.Domain;

namespace Laptrinhweb2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) :
            base(dbContextOptions)
        {
            //constructor
        }
        //define C# model
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {   //có thể định nghĩa mối quan hệ giữa các table bằng Fluent API
            modelBuilder .Entity<Book_Authors>()
                .HasOne(b => b.Book)
                .WithMany(ba => ba.Book_Authors)
                .HasForeignKey(bi => bi.BookId);
            modelBuilder .Entity<Book_Authors>()
                .HasOne(a => a.Author)
                .WithMany(ba => ba.Book_Authors)
                .HasForeignKey(ai => ai.AuthorId);
        }
        public DbSet<Books> Books { get; set; }
        public DbSet<Authors> Authors { get; set; }
        public DbSet<Book_Authors> Book_Authors { get; set; }
        public DbSet<Publishers> Publishers { get; set; }
        public object Books_Authors { get; internal set; }
    }
}
