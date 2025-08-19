using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Reports.Domain.MGT.Contracts.Infra;
using Reports.Domain.MGT.Dtos;
using Reports.Infrastructure.Helpers;

namespace Reports.Infrastructure.MGT;

public class MGTReader : IMGTReader
{
    private readonly DBStringsConn _conn;

    public MGTReader(DBStringsConn conn)
    {
        _conn = conn;
    }

    public async Task<IEnumerable<SubjectByCareerDto>> GetSubjectsByCareerAsync(int carreraId)
    {
        using var connection = new SqlConnection(_conn.Hub);
        await connection.OpenAsync();

        var parameters = new DynamicParameters();
        parameters.Add("@CarreraId", carreraId);

        var result = await connection.QueryAsync<SubjectByCareerDto>(
            "[dbo].[rpt_mgt_subjects_by_career]",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        return result;
    }
}