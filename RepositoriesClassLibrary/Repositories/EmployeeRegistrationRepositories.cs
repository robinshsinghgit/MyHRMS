using MyAppData.Context;
using MyAppData.Entities;
using RepositoriesClassLibrary.RepositoriesInterface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.Repositories
{
    public class EmployeeRegistrationRepositories: IEmployeeRegistrationRepositories
    {
        private readonly AppDbContext _context;
        public EmployeeRegistrationRepositories(AppDbContext context)
        {
            _context=context;
        }
        public void Add(EmployeeRegistration EmpRegis)
        {
            _context.EmployeeRegistrations.Add(EmpRegis);
        }
        public void Update(EmployeeRegistration EmpRegis)
        {
            _context.EmployeeRegistrations.Update(EmpRegis);
        }
        public void Delete(EmployeeRegistration EmpRegis)
        {
            _context.EmployeeRegistrations.Remove(EmpRegis);
        }
        public List<EmployeeRegistration> GetAllEmployee()
        {
            return _context.EmployeeRegistrations.Where(x=>x.IsActive == true).ToList();
        }
        public EmployeeRegistration? GetEmployeeByEmpIds(int? Id)
        {
            return _context.EmployeeRegistrations.Where(x => x.EmployeeId == Id & x.IsActive==true).FirstOrDefault();
        }
    }
}
