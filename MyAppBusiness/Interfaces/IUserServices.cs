using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Interfaces
{
    public interface IUserServices
    {
        AddUpdateDeleteResponse Login(LoginRequestModelDTOs objreq);
        AddUpdateDeleteResponse LayoutDetail(LayoutDetailRequestDTOs objreq);
    }
}
