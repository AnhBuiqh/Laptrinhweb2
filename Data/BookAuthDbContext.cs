using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Laptrinhweb2.Data
{
    public class BookAuthDbContext : IdentityDbContext    
    {
        public BookAuthDbContext(DbContextOptions<BookAuthDbContext> options) : 
            base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            var readerRoleId = "b74ddd14-6340-4840-95c2-db12554843e5";
            var writerRoleId = "c74ddd14-6340-4840-95c2-db12554843e5";
            base.OnModelCreating(builder);
            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "Read".ToUpper()
                },
                new IdentityRole
                {
                    Id = writerRoleId,
                    ConcurrencyStamp = writerRoleId,
                    Name = "Writer",
                    NormalizedName = "Write".ToUpper()
                }
            };
            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}
