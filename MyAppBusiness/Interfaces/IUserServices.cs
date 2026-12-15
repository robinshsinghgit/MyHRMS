
using ModelClassLibrary.RequestModelDTOs;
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
        AddUpdateDeleteResponse MenuList(LayoutDetailRequestDTOs objreq);
    }
}
