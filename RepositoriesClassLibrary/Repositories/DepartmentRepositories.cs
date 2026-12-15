using Microsoft.EntityFrameworkCore;
using MyAppData.Context;
using MyAppData.Entities;
using RepositoriesClassLibrary.RepositoriesInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.Repositories
{
    public class DepartmentRepositories:IDepartmentRepositories
    {
        private readonly AppDbContext _context;
        public DepartmentRepositories(AppDbContext context)
        {
            _context = context;
        }
        public void Add(MstDepartment Depart)
        {
            _context.MstDepartments.Add(Depart);
        }
        public void Update(MstDepartment Depart)
        {
            _context.MstDepartments.Update(Depart);
        }
        public void Delete(MstDepartment Depart)
        {
            _context.MstDepartments.Remove(Depart);
        }
        public List<MstDepartment> GetAllDepartment()
        {
            return _context.MstDepartments.Where(x => x.Status == 1).ToList();
        }
        public MstDepartment GetDepartmentByIds(int? Id)
        {
            return _context.MstDepartments.Where(x => x.DeptId == Id && x.Status == 1).FirstOrDefault();
        }
    }
}
