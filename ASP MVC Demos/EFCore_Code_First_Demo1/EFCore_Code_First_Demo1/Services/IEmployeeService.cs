using EFCore_Code_First_Demo1.Models;

namespace EFCore_Code_First_Demo1.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetAll();
        Employee? GetById(int id);
        bool Create(Employee employee);
        bool update(Employee existing,Employee input);
        bool Delete(int id);
    }
}
