using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.RepositoriesInterface
{
    public interface IDesignationRepositories
    {
        void Add(MstDesignation Desig);
        void Update(MstDesignation Desig);
        void Delete(MstDesignation Desig);
        List<MstDesignation> GetAllDesignation();
        MstDesignation? GetDesignationByDepartIds(int? Id);
        MstDesignation? GetDesignationByDesigIds(int? Id);
    }
}
