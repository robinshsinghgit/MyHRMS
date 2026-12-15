using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.RequestModelDTOs
{
    public class AllEmployeeRequestDTOs
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string DepartmentId { get; set; }
        public string DesignationId { get; set; }
        public int? PageNumber { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}
