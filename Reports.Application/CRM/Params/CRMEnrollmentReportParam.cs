using BC.Reports.Core.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Application.CRM.Params
{
    public  class CRMEnrollmentReportParam:ParamBase
    {
        public int recordOriginId { get; set; }
        public int? educationTypeId{get;set;}
        public int? academicUnitId{get;set;}
        public int? careerId{get;set;}
        public int? startYear{get;set;}
        public int? endYear{get;set;}
    }
}
