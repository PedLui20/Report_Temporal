using Dapper;
using Microsoft.Data.SqlClient;
using Reports.Domain.CRM.Contracts.Infra;
using Reports.Domain.CRM.Dtos;
using Reports.Infrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Infrastructure.CRM
{
    public class CRMReader : ICRMReader
  
    {
        private readonly DBStringsConn _conn;
        public CRMReader(DBStringsConn conn) { 
        
            _conn = conn;
        }

       
        public async Task<IEnumerable<BaseDto>> GetContactsByPriorityAsync(int typePriority)
        {
            using var connection = new SqlConnection(_conn.Crm);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@typePriority", typePriority);

            var result = await connection.QueryAsync<BaseDto>(
                "[CRM].[GetContactsByPriority]", 
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<DataReportDto> ReportEnrollmentAsync(int recordOriginId, int? educationTypeId, int? academicUnitId, int? careerId, int? startYear, int? endYear)
        {
            using var connection = new SqlConnection(_conn.Hub);
            await connection.OpenAsync();

            // 1. Obtener datos básicos del reporte
            var recordOrigin = await connection.QueryFirstOrDefaultAsync<RecordOriginDto>(
                "SELECT Id, Name FROM GTH.RecordOrigin WHERE Id = @RecordOriginId",
                new { RecordOriginId = recordOriginId });

            // 2. Ejecutar el procedimiento almacenado
            var parameters = new DynamicParameters();
            parameters.Add("RecordOriginId", recordOriginId);
            parameters.Add("EducationTypeId", educationTypeId);
            parameters.Add("AcademicUnitId", academicUnitId);
            parameters.Add("CareerId", careerId);
            parameters.Add("StartYear", startYear);
            parameters.Add("EndYear", endYear);

            // 3. Obtener resultados del SP
            var results = await connection.QueryAsync<EducationResultDto>(
                "sp_ReportEnrollment",
                parameters,
                commandType: CommandType.StoredProcedure);

            // 4. Procesar resultados
            var reportData = new DataReportDto
            {
                RecordOriginId = recordOriginId,
                RecordOriginName = recordOrigin?.Name ?? "Origen desconocido",
                Educations = new List<EducationDto>()
            };

            // Agrupar por educación
            var educationGroups = results.GroupBy(r => new { r.EducationId, r.EducationName });

            foreach (var group in educationGroups)
            {
                var education = new EducationDto
                {
                    Id = group.Key.EducationId,
                    Name = group.Key.EducationName,
                    YearlyEnrollments = new List<YearlyEnrollmentDto>(),
                    TotalEnrollments = 0
                };

                // Procesar cada año y agregar a YearlyEnrollments
                foreach (var yearData in group.OrderBy(y => y.Year))
                {
                    var yearlyEnrollment = new YearlyEnrollmentDto(
                        yearData.Year.ToString(),
                        yearData.Enrollments,
                        yearData.IsPeakYear);

                    education.YearlyEnrollments.Add(yearlyEnrollment);
                    education.TotalEnrollments += yearData.Enrollments;
                }

                // Identificar el año pico (si existe)
                var peakYearData = group.FirstOrDefault(y => y.IsPeakYear);
                if (peakYearData != null)
                {
                    education.PeakYear = new PeakYearDto
                    {
                        Year = peakYearData.Year.ToString(),
                        Enrollments = peakYearData.Enrollments,
                        AllYears = education.YearlyEnrollments,
                        Total = education.TotalEnrollments
                    };
                }

                reportData.Educations.Add(education);
            }

            // Calcular totales generales
            reportData.TotalEnrollments = reportData.Educations.Sum(e => e.TotalEnrollments);
            reportData.TotalEducationEnrollments = reportData.Educations.Sum(e => e.TotalEnrollments);
            reportData.EducationCount = reportData.Educations.Count;

            // Determinar rango de años
            if (reportData.Educations.Any() && reportData.Educations.First().YearlyEnrollments.Any())
            {
                reportData.StartYear = reportData.Educations
                    .SelectMany(e => e.YearlyEnrollments)
                    .Min(y => y.Year) ?? "";

                reportData.EndYear = reportData.Educations
                    .SelectMany(e => e.YearlyEnrollments)
                    .Max(y => y.Year) ?? "";
            }

            return reportData;
        }
    }
}
