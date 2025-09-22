using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; // or api.Models depending on your root namespace

namespace api.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser> //This creates a custom database context class.
                                                                   //DbContext is the base class provided by EF Core

    {
        public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            //It calls the base DbContext constructor using : base(...).
        }
        public DbSet<Stock> Stocks { get; set; } //DbSet<T> represents a table in your database.(Creates Stocks table)
        public DbSet<Comment> Comments { get; set; } //Creates Comments table
        public DbSet<Portfolio> Portfolios { get; set; } //Creates Portfolios table
        public DbSet<AppUser> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Portfolio>()
                .HasKey(p => new { p.AppUserId, p.StockId }); //Composite key for Portfolio table
            builder.Entity<Portfolio>()
                .HasOne(u => u.AppUser)
                .WithMany(u => u.Portfolios)
                .HasForeignKey(p => p.AppUserId); //Foreign key relationship with AppUser
            builder.Entity<Portfolio>()
               .HasOne(u => u.Stock)
               .WithMany(u => u.Portfolios)
               .HasForeignKey(p => p.StockId);
            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Name = "User",
                    NormalizedName = "USER"
                },
            };
            //builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}