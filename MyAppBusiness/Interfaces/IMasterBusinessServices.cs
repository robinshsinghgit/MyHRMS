

using ModelClassLibrary.RequestModelDTOs;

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
