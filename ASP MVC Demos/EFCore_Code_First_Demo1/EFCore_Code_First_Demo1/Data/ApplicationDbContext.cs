using EFCore_Code_First_Demo1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore_Code_First_Demo1.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
    }
}
