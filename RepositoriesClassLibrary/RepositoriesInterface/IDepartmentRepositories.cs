using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.RepositoriesInterface
{
    public interface IDepartmentRepositories
    {
        void Add(MstDepartment Depart);
        void Update(MstDepartment Depart);
        void Delete(MstDepartment Depart);
        List<MstDepartment> GetAllDepartment();
        MstDepartment GetDepartmentByIds(int? Id);
    }
}
