using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;
using Pioneer;

namespace Data_Access
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        // Define DbSets for your entities here
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeePropertyValue> EmployeePropertyValues { get; set; }
        public DbSet<CustomProperty> CustomProperties { get; set; }
        public DbSet<CustomPropertyDropdownValue> CustomPropertyDropdownValues { get; set; }

    }
}
