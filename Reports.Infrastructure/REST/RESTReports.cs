using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Reports.Domain.GTH.Dtos;
using Reports.Domain.REST.Contracts.Infra;
using Reports.Domain.REST.Dtos;
using Reports.Infrastructure.Helpers;

namespace Reports.Infrastructure.REST;

public class RESTReder : IRESTReader
{
    private readonly DBStringsConn _conn;

    public RESTReder(DBStringsConn conn)
    {
        _conn = conn;
    }
    public async Task<IEnumerable<ReservationDto>> SearchReservationsAsync(DateTime? FechaInicio, DateTime? FechaFin, string? LoungesIds, string? MealPeriodIds,
        string? RolesNames, bool? Status,string? PaymentMethods)
    {
        using var connection = new SqlConnection(_conn.Restaurant);
        await connection.OpenAsync();

        var parametros = new DynamicParameters();
        parametros.Add("@FechaInicio", @FechaInicio);
        parametros.Add("@FechaFin", FechaFin);
        parametros.Add("@LoungesIds", LoungesIds);
        parametros.Add("@MealPeriodIds", MealPeriodIds);
        parametros.Add("@RolesNames", RolesNames);
        parametros.Add("@Status", Status);
        parametros.Add("@PaymentMethods", PaymentMethods);

        var resultado = await connection.QueryAsync<ReservationDto>(
            "[dbo].[reporte_reservas_por_detalle]", 
            parametros,           
            commandType: CommandType.StoredProcedure
        );

        return resultado;
    }

    public async Task<IEnumerable<PersonReservationDto>> GetPersonsByIdsAsync(IEnumerable<int> ids)
    {
        using var connection = new SqlConnection(_conn.Hub);
        await connection.OpenAsync();

        // Evitamos pasar un IEnumerable vacío a IN
        if (!ids.Any())
            return new List<PersonReservationDto>();

        var query = @"
                SELECT 
                    Id, 
                    name + ' ' + lastNameFather + ' ' + lastNameMother AS FullName
                FROM 
                    GTH.Person
                WHERE 
                    Id IN @Ids";


        var result = await connection.QueryAsync<PersonReservationDto>(query, new { Ids = ids.Distinct() });
        return result;
    }
}