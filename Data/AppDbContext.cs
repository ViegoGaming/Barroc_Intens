using Barroc_Intens.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barroc_Intens.Data
{

    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;port=3306;database=Barroc_Intens;user=root;password=",
                ServerVersion.Parse("8.0.30")
            );
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    Name = "john doe",
                    Email = "john.doe@example.com",
                    Password = "password123",
                    Role = "Employee",
                    Department = "Inkoop"
                }
            );
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Email = "jane.smith@example.com",
                    Password = "password456",
                    Role = "Employee",
                    Department = "Inkoop"
                }
            );
        }
    }
}
