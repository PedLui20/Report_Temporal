using Reports.Domain.MGT.Dtos;

namespace Reports.Domain.MGT.Contracts.Infra;

public interface IMGTReader
{
    Task<IEnumerable<SubjectByCareerDto>> GetSubjectsByCareerAsync(int carreraId);
}