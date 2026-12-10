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
    }
}
