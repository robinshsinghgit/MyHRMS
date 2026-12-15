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
    public class DesignationRepositories: IDesignationRepositories
    {
        private readonly AppDbContext _context;
        public DesignationRepositories(AppDbContext context)
        {
            _context = context;
        }
        public void Add(MstDesignation Desig)
        {
            _context.MstDesignations.Add(Desig);
        }
        public void Update(MstDesignation Desig)
        {
            _context.MstDesignations.Update(Desig);
        }
        public void Delete(MstDesignation Desig)
        {
            _context.MstDesignations.Remove(Desig);
        }
        public List<MstDesignation> GetAllDesignation()
        {
            return _context.MstDesignations.ToList();
        }
        public MstDesignation? GetDesignationByDepartIds(int? Id)
        {
            return _context.MstDesignations.Where(x => x.DeptId == Id).FirstOrDefault();
        }
        public MstDesignation? GetDesignationByDesigIds(int? Id)
        {
            return _context.MstDesignations.Where(x => x.DesigId == Id).FirstOrDefault();
        }
    }
}
