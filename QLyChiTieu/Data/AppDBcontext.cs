using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using QLyChiTieu.Models;


namespace QLyChiTieu.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=ExpenseTrackerDb") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }

    public class AppDbInitializer : CreateDatabaseIfNotExists<AppDbContext>
    {
        protected override void Seed(AppDbContext ctx)
        {

            ctx.Categories.Add(new Category { Name = "Lương", IsIncome = true });
            ctx.Categories.Add(new Category { Name = "Ăn uống", IsIncome = false });
            ctx.Categories.Add(new Category { Name = "Di chuyển", IsIncome = false });
            base.Seed(ctx);
        }
    }
}
