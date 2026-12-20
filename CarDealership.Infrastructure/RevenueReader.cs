using CarDealership.Application;
using Dapper;
using Npgsql;

namespace CarDealership.Infrastructure;

public class RevenueReader(string connectionString) : IRevenueReader
{
    public async Task<IReadOnlyList<RevenueDto>> ReadAsync(CancellationToken ct)
    {
        const string sql = """
            SELECT c."Id" AS "CarId", c."Model" AS "Model",
                   COUNT(o."Id")::int AS "Sold", COALESCE(SUM(o."TotalAmount"), 0) AS "Revenue"
            FROM "Cars" c
            LEFT JOIN "Orders" o ON o."CarId" = c."Id" AND o."Status" = @Status
            GROUP BY c."Id", c."Model"
            ORDER BY c."Id"
            """;
        await using var connection = new NpgsqlConnection(connectionString);
        var rows = await connection.QueryAsync<RevenueDto>(new CommandDefinition(sql, new { Status = 1 }, cancellationToken: ct));
        return rows.ToList();
    }
}
