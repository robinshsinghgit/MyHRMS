using MyAppBusiness.DTOs;
using MyAppBusiness.Interfaces;
using MyAppData.Context;
using MyAppData.Entities;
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
        public MasterBusinessServices(AppDbContext context)
        {
            _context = context;
        }

        public AddUpdateDeleteResponse GetCountryList()
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            try
            {
                var CountryList = _context.Countries.ToList();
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
                var DepartmentList= _context.MstDepartments.Where(x=>x.Status==1).ToList();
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
                var DepartmentList = _context.MstDesignations.Where(x => x.Status == 1 && x.DeptId==DepartId).ToList();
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
                var StateList = _context.States.Where(x=>x.CountryId==CId && x.IsActive==true).ToList();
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
                var CityList = _context.Cities.Where(x => x.StateId == SId && x.IsActive == true).ToList();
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
