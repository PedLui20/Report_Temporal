using Reports.Domain.GTH.Dtos;
using Reports.Domain.MGT.Dtos;

namespace Reports.Domain.GTH.Contracts.Infra
{
    public interface IGTHReader
    {
        Task<IEnumerable<PersonDto>> SearchPersonsAsync(string filter, DateTime? bornDateFrom, DateTime? bornDateTo);



    }
}
