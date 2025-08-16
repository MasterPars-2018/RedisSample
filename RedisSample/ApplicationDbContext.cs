using Microsoft.EntityFrameworkCore;
using RedisSample.Models;

namespace RedisSample
{
    public class ApplicationDbContext:DbContext
    {

        public DbSet<User> Users { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> contextOptions) :base(contextOptions)
        {
            
        }
    }
}
