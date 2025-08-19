using Reports.Domain.Dtos.GTH;
using Reports.Domain.GTH.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Domain.Contracts.Infra
{
    public interface IGTHReader
    {
        Task<IEnumerable<PersonDto>> SearchPersonsAsync(string filter, DateTime? bornDateFrom, DateTime? bornDateTo);

        Task<IEnumerable<EmployeeDto>> SearchEmployeesAsync(string filter, DateTime? bornDateFrom, DateTime? bornDateTo, bool includeAllPersons);
        

    }
}
