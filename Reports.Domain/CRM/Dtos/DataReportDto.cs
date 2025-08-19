using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Domain.CRM.Dtos
{
    public class DataReportDto
    {
        public int RecordOriginId { get; set; }
        public string RecordOriginName { get; set; }
        public int TotalEnrollments { get; set; }
        public string StartYear { get; set; }
        public string EndYear { get; set; }
        public List<EducationDto> Educations { get; set; }
        public int TotalEducationEnrollments { get; set; }
        public int EducationCount { get; set; }
    }

    public class EducationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public PeakYearDto PeakYear { get; set; }
        public List<YearlyEnrollmentDto> YearlyEnrollments { get; set; }
        public int TotalEnrollments { get; set; }
    }

    public class PeakYearDto
    {
        public string Year { get; set; }
        public int Enrollments { get; set; }
        public List<YearlyEnrollmentDto> AllYears { get; set; }
        public int Total { get; set; }
    }

    public class YearlyEnrollmentDto
    {
        public YearlyEnrollmentDto(string year, int enrollments, bool isPeakYear)
        {
            Year = year;
            Enrollments = enrollments;
            IsPeakYear = isPeakYear;
        }

        public string Year { get; set; }
        public int Enrollments { get; set; }
        public bool IsPeakYear { get; set; }
    }
    public class RecordOriginDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public  class EducationResultDto
    {
        public int EducationId { get; set; }
        public string EducationName { get; set; }
        public int Year { get; set; }
        public int Enrollments { get; set; }
        public bool IsPeakYear { get; set; }
    }
}
