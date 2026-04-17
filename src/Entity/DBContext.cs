using Microsoft.EntityFrameworkCore;
using Personal_Budget_Tracker_Api.Model;

namespace Personal_Budget_Tracker_Api.Entity
{
    public class DBContext:DbContext
    {
        public DBContext(DbContextOptions<DBContext> options):base(options) { }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Bill> bills { get; set; }
        public DbSet<BillItem> BillItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(u => u.Role).HasDefaultValue("User");
            

        }
    }
}
