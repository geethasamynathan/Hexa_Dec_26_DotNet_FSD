using EFCore_Code_First_Demo1.Models;

namespace EFCore_Code_First_Demo1.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        Employee? GetById(int id);
        bool EmailExists(string email,int excludeId=0);
        void Add(Employee employee);
        void Save();
        void Delete(Employee employee);
    }
}
