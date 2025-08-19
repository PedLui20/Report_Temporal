using BC.Reports.Core.Attributes;
using BC.Reports.Core.Builders;
using Reports.Application.MGT.Params;
using Reports.Domain.MGT.Contracts.Infra; // MGT, no GTH

namespace Reports.Application.MGT;

[ReportLayout(Definition = @"MGT.Layout.MgtSubjectByCareerReport.cshtml")]
public class MgtSubjectByCareerReport : LocalReport<MgtSubjectByCareerParam>
{
    private readonly IMGTReader _mgtReader;

    public MgtSubjectByCareerReport(IMGTReader mgtReader)
    {
        _mgtReader = mgtReader;
    }

    public override async Task PrepareDataAsync()
    {
        var subjects = await _mgtReader.GetSubjectsByCareerAsync(Parameter.CarreraId);
        AddDataSource("DSSubjects", subjects);
        AddLayoutParameter("Title", Parameter.Title);
    }
}