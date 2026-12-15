
using ModelClassLibrary.RequestModelDTOs;
using MyAppBusiness.Interfaces;
using MyAppData.Context;
using MyAppData.Entities;
using RepositoriesClassLibrary.RepositoriesInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyAppBusiness.Services
{
    public class MasterBusinessServices: IMasterBusinessServices
    {
        private readonly AppDbContext _context;
        private readonly IStateRepositories _stateRepositories;
        private readonly IDepartmentRepositories _departmentRepositories;
        private readonly ICountryRepositories _countryRepositories;
        private readonly IDesignationRepositories _designationRepositories;
        public MasterBusinessServices(AppDbContext context, IStateRepositories stateRepositories, IDepartmentRepositories departmentRepositories, ICountryRepositories countryRepositories, 
            IDesignationRepositories designationRepositories)
        {
            _context = context;
            _stateRepositories = stateRepositories;
            _departmentRepositories = departmentRepositories;
            _countryRepositories = countryRepositories;
            _designationRepositories=designationRepositories;
        }

        public AddUpdateDeleteResponse GetCountryList()
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            try
            {
                var CountryList = _countryRepositories.GetAllCountries();
                objRes.Status = true;
                objRes.Message = "Data Found!!!";
                objRes.Data = CountryList;
                return objRes;
            }
            catch (Exception e)
            {
                return objRes;
            }
        }
        public AddUpdateDeleteResponse GetDepartmentList()
        {
            AddUpdateDeleteResponse objRes=new AddUpdateDeleteResponse();
            try
            {
                var DepartmentList= _departmentRepositories.GetAllDepartment();
                objRes.Status = true;
                objRes.Message = "Data Found!!!";
                objRes.Data = DepartmentList;
                return objRes;
            }
            catch(Exception e)
            {
                return objRes;
            }
        }
       
        public AddUpdateDeleteResponse GetDesignationByDepartmentList(int? DepartId)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            try
            {
                var DepartmentList = _designationRepositories.GetDesignationByDepartIds(DepartId);
                objRes.Status = true;
                objRes.Message = "Data Found!!!";
                objRes.Data = DepartmentList;
                return objRes;
            }
            catch (Exception e)
            {
                return objRes;
            }
        }
        public AddUpdateDeleteResponse GetStateByCountryList(int? CId)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            try
            {
                var StateList = _stateRepositories.GetStateByCountryId(CId);
                objRes.Status = true;
                objRes.Message = "Data Found!!!";
                objRes.Data = StateList;
                return objRes;
            }
            catch (Exception e)
            {
                return objRes;
            }
        }
        public AddUpdateDeleteResponse GetCityByStateList(int? SId)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            try
            {
                var CityList = _stateRepositories.GetStateByIds(SId);
                objRes.Status = true;
                objRes.Message = "Data Found!!!";
                objRes.Data = CityList;
                return objRes;
            }
            catch (Exception e)
            {
                return objRes;
            }
        }
    }
}
