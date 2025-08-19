using Reports.Domain.CRM.Dtos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Domain.CRM.Contracts.Infra
{
    public interface ICRMReader
    {
        Task<IEnumerable<BaseDto>> GetContactsByPriorityAsync(int typePriority);
        Task<DataReportDto> ReportEnrollmentAsync(int recordOriginId, int? educationTypeId,
        int? academicUnitId, int? careerId, int? startYear, int? endYear);
    };
}
