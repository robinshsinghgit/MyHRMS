using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ModelClassLibrary.RequestModelDTOs;
using ModelClassLibrary.ResponseModelDTOs;
using MyAppBusiness.Interfaces;
using MyAppData.Context;
using MyAppData.Entities;
using RepositoriesClassLibrary.RepositoriesInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnitOfWorkClassLibrary.UnitOfWorkInterface;


namespace MyAppBusiness.Services
{
    public class EmployeeRegistrationService : IEmployeeRegistrationServices
    {
        private readonly AppDbContext _context;
        private readonly IUtilityServices _utilityServices;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmployeeRegistrationRepositories _employeeRegistrationReposetory;
        private readonly IUnitOfWork _unitofwork;

        public EmployeeRegistrationService(AppDbContext context, IUtilityServices utilityServices, IConfiguration configuration, IHttpContextAccessor httpContextAccessor,
            IEmployeeRegistrationRepositories employeeRegistrationReposetory, IUnitOfWork unitofwork)
        {
            _context = context;
            _utilityServices = utilityServices;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _employeeRegistrationReposetory = employeeRegistrationReposetory;
            _unitofwork = unitofwork;
        }

        public AddUpdateDeleteResponse UpdateEmployeeByEmployeeId(EmployeeRegistrationUpdateRequestDTOs objreq)
        {
            AddUpdateDeleteResponse objres = new AddUpdateDeleteResponse();

            try
            {
                var employee = _employeeRegistrationReposetory.GetEmployeeByEmpIds(objreq.EmployeeId);

                if (employee == null)
                {
                    objres.Status = false;
                    objres.Message = "Employee not found.";
                    return objres;
                }

                if (!DateTime.TryParseExact(objreq.DateOfBirth,"dd/MM/yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None, out DateTime dob))
                {
                    objres.Status = false;
                    objres.Message = "Invalid Date Format. Use dd/MM/yyyy.";
                    return objres;
                }

                if (!string.IsNullOrWhiteSpace(objreq.ProfilePicture))
                {
                    employee.ProfileImage = _utilityServices.SaveBase64Image(objreq.ProfilePicture);
                }

                employee.FirstName = objreq.FirstName;
                employee.LastName = objreq.LastName;
                employee.Gender = objreq.Gender;
                employee.AddressLine1 = objreq.AddressLine1;
                employee.AddressLine2 = objreq.AddressLine2;
                employee.DateOfBirth = dob;
                employee.Email = objreq.Email;
                employee.Salary = objreq.Salary;
                employee.Country = objreq.Country;
                employee.State = objreq.State;
                employee.City = objreq.City;
                employee.Department = objreq.Department;
                employee.Designation = objreq.Designation;
                employee.Username = objreq.Username;
                employee.PhoneNumber = objreq.MobileNumber;
                employee.PostalCode = objreq.PostalCode;
                employee.UpdatedAt = DateTime.Now;

                _employeeRegistrationReposetory.Update(employee);

                int result = _unitofwork.Complete();

                objres.Status = result > 0;
                objres.Message = result > 0
                    ? "Record updated successfully."
                    : "No changes were made.";
            }
            catch (Exception ex)
            {
                objres.Status = false;
                objres.Message = "An error occurred while updating employee.";
            }

            return objres;
        }
        public AddUpdateDeleteResponse GetEmployee(AllEmployeeRequestDTOs objreq)
        {
            AddUpdateDeleteResponse objres = new AddUpdateDeleteResponse();

            List<AllEmployeeresponseDTOs> lst = new List<AllEmployeeresponseDTOs>();

            try
            {
                DateTime FDate;
                DateTime TDate;

                bool isDateValidF = DateTime.TryParseExact(objreq.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FDate);
                if (!isDateValidF)
                {
                    objres.Status = false;
                    objres.Message = "Invalid Date Format";
                    return objres;
                }
                bool isDateValidT = DateTime.TryParseExact(objreq.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out TDate);
                if (!isDateValidT)
                {
                    objres.Status = false;
                    objres.Message = "Invalid Date Format";
                    return objres;
                }
                string conStr = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("ProGetAllEmployeeDetailList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FromDate", FDate);
                    cmd.Parameters.AddWithValue("@ToDate", TDate);
                    cmd.Parameters.AddWithValue("@PageNumber", objreq.PageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", objreq.PageSize);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lst.Add(new AllEmployeeresponseDTOs
                        {
                            
                            EmployeeID = Convert.ToInt32(dr["EmployeeID"]),
                            FirstName = dr["FirstName"].ToString(),
                            LastName = dr["LastName"].ToString(),
                            Gender = dr["Gender"].ToString(),
                            DateOfBirth = dr["DateOfBirth"].ToString(),
                            PhoneNumber = dr["PhoneNumber"].ToString(),
                            AddressLine1 = dr["AddressLine1"].ToString(),
                            AddressLine2 = dr["AddressLine2"].ToString(),
                            Country = Convert.ToInt32(dr["Country"]),
                            CountryName = dr["CountryName"].ToString(),
                            State = Convert.ToInt32(dr["State"]),
                            StateName = dr["StateName"].ToString(),
                            City = Convert.ToInt32(dr["City"]),
                            CityName = dr["CityName"].ToString(),
                            Username = dr["Username"].ToString(),
                            Email = dr["Email"].ToString(),
                            DepartmentName = dr["DepartmentName"].ToString(),
                            DesignationName = dr["DesignationName"].ToString(),
                            Salary = (decimal?)(dr["Salary"]),

                            ProfileImage = string.IsNullOrWhiteSpace(dr["ProfileImage"]?.ToString()) ? "/IMG/ProfilePicNotAvaliable.png" : dr["ProfileImage"].ToString()
                            //ProfileImage = dr["ProfileImage"].ToString()
                        });
                    }

                    int totalRecords = 0;

                    if (dr.NextResult())
                    {
                        if (dr.Read())
                        {
                            totalRecords = Convert.ToInt32(dr["TotalRecords"]);
                        }
                    }

                    objres.Status = true;
                    objres.Message = "Data Found";
                    objres.Data = lst;
                    objres.TotalRecords = totalRecords;
                }
            }
            catch (Exception ex)
            {
                objres.Status = false;
                objres.Message = ex.Message;
            }

            return objres;
        }
        public AddUpdateDeleteResponse AddEmployee(EmployeeRegistrationRequestDTOs objReq)
        {
            AddUpdateDeleteResponse objres=new AddUpdateDeleteResponse();
            try
            {
                EmployeeRegistration objT=new EmployeeRegistration();
                if (objReq == null)
                {
                    objres.Status = false;
                    objres.Message = "Invalid Request !!!";
                    return objres;
                }
                DateTime dob;

                bool isDateValid = DateTime.TryParseExact(objReq.DateOfBirth, "dd/MM/yyyy",CultureInfo.InvariantCulture, DateTimeStyles.None,out dob);
                if (!isDateValid)
                {
                    objres.Status = false;
                    objres.Message = "Invalid Date Format";
                    return objres;
                }

                string imagePath = _utilityServices.SaveBase64Image(objReq.ProfilePicture);

                objT.FirstName = objReq.FirstName;
                objT.LastName = objReq.LastName;
                objT.Gender = objReq.Gender;
                objT.AddressLine1 = objReq.AddressLine1;
                objT.AddressLine2 = objReq.AddressLine2;
                objT.DateOfBirth = dob;
                objT.Email = objReq.Email;
                objT.Salary = objReq.Salary;
                objT.Country = objReq.Country;
                objT.State = objReq.State;
                objT.City = objReq.City;
                objT.Department = objReq.Department;
                objT.Designation = objReq.Designation;
                objT.PasswordHash = _utilityServices.HashPassword(objReq.PasswordHash);
                objT.Username = objReq.Username;
                objT.HireDate = DateTime.Now;
                objT.CreatedAt = DateTime.Now;
                objT.UpdatedAt = DateTime.Now;
                objT.PhoneNumber = objReq.MobileNumber;
                objT.PostalCode = objReq.PostalCode;
                objT.ProfileImage = imagePath;
                _employeeRegistrationReposetory.Add(objT);
                int i=_unitofwork.Complete();
                if(i>0)
                {
                    objres.Status = true;
                    objres.Message = "Data Inserted!!!";
                    return objres;
                }
                else
                {
                    objres.Status = false;
                    objres.Message = "Internal server Error";
                    return objres;
                }
                    return objres;
            }
            catch (Exception ex)
            {
                objres.Status = false;
                objres.Message = "Error Occured !!!";
                return objres;
            }
        }
        public AddUpdateDeleteResponse GetEmployeeById(int? EID)
        {
            AllEmployeeresponseDTOs objEmpRes = new AllEmployeeresponseDTOs();
            AddUpdateDeleteResponse objres = new AddUpdateDeleteResponse();
            try
            {

                var EmpDetail = _employeeRegistrationReposetory.GetEmployeeByEmpIds(EID);
                if (EmpDetail != null)
                {
                    objres.Status=true;
                    objres.Message = "Data Found!!!";
                    objres.Data = EmpDetail;
                }

                return objres;
            }
            catch (Exception ex)
            {
                objres.Status = false;
                objres.Message = "Error Occured !!!";
                return objres;
            }
        }
        public AddUpdateDeleteResponse GetAllEmployeeForDropDwn()
        {
            UserPermissionResponseDTOs objEmpRes = new UserPermissionResponseDTOs();
            List<MainMenuListResponseDTOs>objMMenuList=new List<MainMenuListResponseDTOs>();
            List<MenuListResponseDTOs> objMenuList = new List<MenuListResponseDTOs>();
            AddUpdateDeleteResponse objres = new AddUpdateDeleteResponse();
            try
            {
                var user = _httpContextAccessor.HttpContext?.User;
                var userName = user?.FindFirst(ClaimTypes.Name)?.Value;
                var email = user?.FindFirst(ClaimTypes.Email)?.Value;
                var role = user?.FindFirst(ClaimTypes.Role)?.Value;

                var EmpDetail = _employeeRegistrationReposetory.GetAllEmployee().ToList();
                var MainMenuList=_context.MstMainMenus.Where(x => x.IsActive==true).OrderBy(x=>x.DisplayOrder).ToList();
                var MenuList=_context.MstMenus.Where(x => x.IsActive==true).OrderBy(x => x.DisplayOrder).ToList();

                foreach(var a in MainMenuList)
                {
                    MainMenuListResponseDTOs obj1=new MainMenuListResponseDTOs();
                    obj1.MainMenuId=a.MainMenuId;
                    obj1.MainMenuName = a.MenuName;
                    obj1.MainMenuURL = a.MenuUrl;
                    obj1.MainMenuIcon = a.Icon;
                    objMMenuList.Add(obj1);
                }
                foreach (var b in MenuList)
                {
                    MenuListResponseDTOs obj2 = new MenuListResponseDTOs();
                    obj2.MainMenuId = b.MainMenuId;
                    obj2.MenuId = b.MenuId;
                    obj2.MenuName = b.SubMenuName;
                    obj2.MenuURL = b.MenuUrl;
                    objMenuList.Add(obj2);
                }
                objEmpRes.MainMenuList = objMMenuList;
                objEmpRes.MenuList = objMenuList;
                objEmpRes.EmpList= EmpDetail;
                if (EmpDetail != null)
                {
                    objres.Status = true;
                    objres.Message = "Data Found!!!";
                    objres.Data = objEmpRes;
                }

                return objres;
            }
            catch (Exception ex)
            {
                objres.Status = false;
                objres.Message = "Error Occured !!!";
                return objres;
            }
        }
    }
}
