using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.RepositoriesInterface
{
    public interface IEmployeeRegistrationRepositories
    {
        void Add(EmployeeRegistration EmpRegis);
        void Update(EmployeeRegistration EmpRegis);
        void Delete(EmployeeRegistration EmpRegis);
        List<EmployeeRegistration> GetAllEmployee();
        EmployeeRegistration? GetEmployeeByEmpIds(int? Id);
    }
}
