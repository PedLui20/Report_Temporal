using BC.Reports.Core.Attributes;
using BC.Reports.Core.Builders;
using Reports.Application.GTH.Params;
using Reports.Domain.GTH.Contracts.Infra;

namespace Reports.Application.GTH;

[ReportLayout(Definition = @"GTH.Layout.GthPersonReport.cshtml")]
public class GthPersonReport : LocalReport<GthPersonReportParam>
{
    private readonly IGTHReader _gTHReader;

    public GthPersonReport(IGTHReader gTHReader)
    {
        _gTHReader = gTHReader;
    }
    public override async Task PrepareDataAsync()
    {
        var peopleFound = await _gTHReader.SearchPersonsAsync(Parameter.Filter, Parameter.BornDateFrom, Parameter.BornDateTo);

        AddDataSource("DSPersons", peopleFound);
        AddLayoutParameter("Title", Parameter.Title);
        AddLayoutParameter("AverageAge", GetAverageAge(peopleFound.Select(p=> p.BirthDate)));
    }

    private double GetAverageAge(IEnumerable<DateTime> birthDates)
    {
        var today = DateTime.Today;
        var ages = birthDates.Select(fecha =>
        {
            int edad = today.Year - fecha.Year;
            if (fecha > today.AddYears(-edad)) edad--; 
            return edad;
        });        
        return Math.Round(ages.Average());
    }
}