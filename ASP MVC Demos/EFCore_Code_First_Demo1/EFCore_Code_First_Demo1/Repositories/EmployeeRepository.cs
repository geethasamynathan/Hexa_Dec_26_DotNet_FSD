using EFCore_Code_First_Demo1.Data;
using EFCore_Code_First_Demo1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore_Code_First_Demo1.Repositories
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<Employee> GetAll()
        {
            return _context.Employees.AsNoTracking().ToList();
        }

        public Employee GetById(int id)
        {
            return _context.Employees.Find(id);
        }
        public bool EmailExists(string email, int excludeId = 0)
        {
            return _context.Employees.Any(e => e.Email == email && e.Id != excludeId);
        }

        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }
        public void Save()
        {
            _context.SaveChanges();
        }

        public void Delete(Employee employee)
        {
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }
    }
}
