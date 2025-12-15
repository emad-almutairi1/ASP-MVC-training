using Microsoft.EntityFrameworkCore;
using WebApplication2mvc.Models;
using WebApplication2mvc.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace WebApplication2mvc.Data
{
    public class AppdbContext : IdentityDbContext<IdentityUser>
    {
        public AppdbContext(DbContextOptions<AppdbContext> options) : base(options)
        {
            
        }

        public DbSet<Item> Items { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Employee> Employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Category>().HasData(
            new Category() { Id = 1, Name = "Select category" },
            new Category() { Id = 2, Name = "com" },
            new Category() { Id = 3, Name = "Mob" },
            new Category() { Id = 4, Name = "El" }
           );

            modelBuilder.Entity<IdentityRole>().HasData(
               new IdentityRole
               {
                   Id = "1", 
                   Name = "Admin",
                   NormalizedName = "ADMIN",
                   ConcurrencyStamp = "admin-stamp" 
               },
                new IdentityRole
                {
                   Id = "2", 
                   Name = "User",
                   NormalizedName = "USER",
                   ConcurrencyStamp = "user-stamp" 
                 });
             
            base.OnModelCreating(modelBuilder);
        }

    }
}
