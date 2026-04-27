using FinanceTracker_Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker_Web.Data
{
    public class AppdbContext : DbContext
    {
        public AppdbContext(DbContextOptions<AppdbContext> options ) : base(options) { }    

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; } 
    }
}
