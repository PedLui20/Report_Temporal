using BC.Reports.Core.Attributes;
using BC.Reports.Core.Builders;
using Reports.Application.REST.Params;
using Reports.Domain.REST.Contracts.Infra;
using Reports.Domain.REST.Dtos;

namespace Reports.Application.REST;
[ReportLayout(Definition = @"REST.Layout.RestRestaurantReport.cshtml")]
public class RestRestaurantReport : LocalReport<RestReservationReportParam>
{
    private readonly IRESTReader _restReader;
    public RestRestaurantReport(IRESTReader restReader)
    {
        _restReader = restReader;
    }
    public override async Task PrepareDataAsync()
    {
        var reservationsFound = (await _restReader.SearchReservationsAsync(
            Parameter.FechaInicio,
            Parameter.FechaFin,
            Parameter.LoungesIds,
            Parameter.MealPeriodIds,
            Parameter.RolesNames,
            Parameter.Status,
            Parameter.PaymentMethods
        )).ToList();
        
        var personIds = reservationsFound.Select(r => r.PersonId).Distinct();
        var persons = (await _restReader.GetPersonsByIdsAsync(personIds))
            .ToDictionary(p => p.id, p => p.FullName);
        
        var enrichedData = reservationsFound.Select(r => new ReservationReportRowDto
        {
            RowNumber = r.RowNumber,
            Id = r.Id,
            ReservationId = r.ReservationId,
            MenuDate = r.MenuDate,
            PaymentMethod = r.PaymentMethod,
            PersonFullName = persons.ContainsKey(r.PersonId) ? persons[r.PersonId] : "N/A",
            UserRoleName = r.UserRoleName,
            LoungeName = r.LoungeName,
            MealTypeGroup = r.MealTypeGroup,
            PersonTypesSummary = r.PersonTypesSummary,
            Quantity = r.Quantity,
            Subtotal = r.Subtotal,
            TotalAmount = r.TotalAmount,
            Status = r.Status,
            ReservationCode = r.ReservationCode,
            PlanName = r.PlanName
        }).ToList();
        
        
        AddDataSource("DSReservation", enrichedData);
        AddLayoutParameter("Title", Parameter.Title);
        AddLayoutParameter("Fecha fin", Parameter.FechaFin);
        
        AddLayoutParameter("FechaInicioParam", Parameter.FechaInicio?.ToString("dd/MM/yyyy") ?? "N/A");
        AddLayoutParameter("FechaFinParam", Parameter.FechaFin?.ToString("dd/MM/yyyy") ?? "N/A");
        AddLayoutParameter("LoungesIdsParam", Parameter.LoungesIds ?? "N/A");
        AddLayoutParameter("MealPeriodIdsParam", Parameter.MealPeriodIds ?? "N/A");
        AddLayoutParameter("RolesNamesParam", Parameter.RolesNames ?? "N/A");
        AddLayoutParameter("StatusParam", Parameter.Status.HasValue ? (Parameter.Status.Value ? "Confirmada" : "Pendiente") : "Ambos");
        AddLayoutParameter("PaymentMethods", Parameter.PaymentMethods ?? "N/A");
    }
}