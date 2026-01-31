using CodeMag.L3.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag.L3.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<SerialNumber> SerialNumbers { get; set; }



        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Seri Numarası için (Unique Constraint) -->
            modelBuilder.Entity<SerialNumber>().HasIndex(s => s.SN).IsUnique();

            // Müşteri GLN Numarası için (Unique Constraint) -->
            modelBuilder.Entity<Customer>().HasIndex(c => c.GLN).IsUnique();

            base.OnModelCreating(modelBuilder);
        }

    }
}
