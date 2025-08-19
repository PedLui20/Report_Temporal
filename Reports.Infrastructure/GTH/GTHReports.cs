using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Reports.Domain.Dtos.GTH;
using Reports.Domain.GTH.Contracts.Infra;
using Reports.Domain.GTH.Dtos;
using Reports.Domain.MGT.Dtos;
using Reports.Infrastructure.Helpers;

namespace Reports.Infrastructure.GTH;

public class GTHReader : IGTHReader
{
    private readonly DBStringsConn _conn;

    public GTHReader(DBStringsConn conn)
    {
        _conn = conn;
    }

    public async Task<IEnumerable<EmployeeDto>> SearchEmployeesAsync(string filter, DateTime? bornDateFrom, DateTime? bornDateTo, bool includeAllPersons)
    {
        using var connection = new SqlConnection(_conn.Hub);
        await connection.OpenAsync();

        var parametros = new DynamicParameters();
        parametros.Add("@filter", @filter);
        parametros.Add("@bornDateFrom", bornDateFrom);
        parametros.Add("@bornDateTo", bornDateTo);
        parametros.Add("@includeAllPersons", includeAllPersons);

        var resultado = await connection.QueryAsync<EmployeeDto>(
            "[dbo].[rpt_gth_employee]",
            parametros,
            commandType: CommandType.StoredProcedure
        );

        return resultado;
    }

    public async Task<IEnumerable<PersonDto>> SearchPersonsAsync(string filter, DateTime? bornDateFrom, DateTime? bornDateTo)
    {
        using var connection = new SqlConnection(_conn.Hub);
        await connection.OpenAsync();

        var parametros = new DynamicParameters();
        parametros.Add("@filter", @filter);
        parametros.Add("@bornDateFrom", bornDateFrom);
        parametros.Add("@bornDateTo", bornDateTo);

        var resultado = await connection.QueryAsync<PersonDto>(
            "[dbo].[rpt_gth_person]", 
            parametros,           
            commandType: CommandType.StoredProcedure
        );

        return resultado;
    }
    
    


    
}