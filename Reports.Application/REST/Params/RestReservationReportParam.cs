using BC.Reports.Core.Params;

namespace Reports.Application.REST.Params
{
    public class RestReservationReportParam : ParamBase
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? LoungesIds { get; set; }
        public string? MealPeriodIds { get; set; }
        public string? RolesNames { get; set; }
        public bool? Status { get; set; }
        public string? PaymentMethods { get; set; }
    }
}

