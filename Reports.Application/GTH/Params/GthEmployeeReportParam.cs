using BC.Reports.Core.Params;


namespace Reports.Application.GTH.Params
{
    public class GthEmployeeReportParam : ParamBase
    {
        public string Filter { get; set; }
        public DateTime? BornDateFrom { get; set; }
        public DateTime? BornDateTo { get; set; }
        public bool IncludeAllPersons { get; set; }
    }
}
