using Reports.Domain.REST.Dtos;

namespace Reports.Domain.REST.Contracts.Infra
{
    public interface IRESTReader
    {
        Task<IEnumerable<ReservationDto>> SearchReservationsAsync(
            DateTime? FechaInicio, 
            DateTime? FechaFin, 
            string? LoungesIds,
            string? MealPeriodIds,
            string? RolesNames,
            bool? Status,
            string? PaymentMethods
            );
        Task<IEnumerable<PersonReservationDto>> GetPersonsByIdsAsync(IEnumerable<int> ids);
    }
}

