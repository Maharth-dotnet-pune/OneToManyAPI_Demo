using Microsoft.EntityFrameworkCore;
using OneToManyAPI_Demo.Models;
using System.Collections.Generic;

namespace OneToManyAPI_Demo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
