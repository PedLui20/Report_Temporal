using BC.Reports.Core.Attributes;
using BC.Reports.Core.Builders;
using Reports.Application.GTH.Params;
using Reports.Domain.Contracts.Infra;

namespace Reports.Application.GTH;

[ReportLayout(Definition = @"GTH.Layout.GthEmployeeReport.cshtml")]
public class GthEmployeeReport : LocalReport<GthEmployeeReportParam>
{
    private readonly IGTHReader _gTHReader;

    public GthEmployeeReport(IGTHReader gTHReader)
    {
        _gTHReader = gTHReader;
    }
    public override async Task PrepareDataAsync()
    {
        var employeesFound = await _gTHReader.SearchEmployeesAsync(Parameter.Filter, Parameter.BornDateFrom, Parameter.BornDateTo, Parameter.IncludeAllPersons);

        AddDataSource("DSEmployee", employeesFound);
        AddLayoutParameter("Title", Parameter.Title);        
    }

}