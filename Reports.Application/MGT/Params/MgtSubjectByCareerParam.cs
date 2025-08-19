using BC.Reports.Core.Params;

namespace Reports.Application.MGT.Params;

public class MgtSubjectByCareerParam : ParamBase
{
    public int CarreraId { get; set; }
    public string Title { get; set; }
}
