using MyAppBusiness.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Interfaces
{
    public interface IMasterBusinessServices
    {
        AddUpdateDeleteResponse GetDepartmentList();
        AddUpdateDeleteResponse GetDesignationByDepartmentList(int? DepartId);
        AddUpdateDeleteResponse GetCountryList();
        AddUpdateDeleteResponse GetStateByCountryList(int? CId);
        AddUpdateDeleteResponse GetCityByStateList(int? SId);
    }
}
