using EFCore_Code_First_Demo1.Models;
using EFCore_Code_First_Demo1.Repositories;

namespace EFCore_Code_First_Demo1.Services
{
    public class EmployeeService:IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public bool Create(Employee employee)
        {
            if (_repository.EmailExists(employee.Email))
            {
                return false;
            }
            _repository.Add(employee);
            return true;
        }

        public bool Delete(int id)
        {
           var employee=_repository.GetById(id);
            if(employee==null)
            {
                return false;  
            }
            _repository.Delete(employee);
            return true;

        }

        public List<Employee> GetAll()
        {
            return _repository.GetAll();
        }

        public Employee? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public bool update(Employee existing, Employee input)
        {
            if (_repository.EmailExists(existing.Email, existing.Id))
            {
                return false;
            }
            existing.Name = input.Name;
            existing.Email = input.Email;
            existing.Department = input.Department;
            existing.Salary = input.Salary;

            _repository.Save();
            return true;

        }
    }
}
