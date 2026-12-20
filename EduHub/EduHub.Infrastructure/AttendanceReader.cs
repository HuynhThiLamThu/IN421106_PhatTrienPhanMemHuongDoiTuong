using Dapper;
using EduHub.Application;
using Npgsql;

namespace EduHub.Infrastructure;

public class AttendanceReader(string connectionString) : IAttendanceReader
{
    public async Task<IReadOnlyList<AttendanceRow>> ReadAsync(CancellationToken ct)
    {
        const string sql = """
            SELECT e."Id" AS "EventId", e."Name" AS "EventName",
              COUNT(r."Id") FILTER (WHERE r."Status" = @Registered)::int AS "Registered",
              COUNT(c."Id")::int AS "Attended"
            FROM "Events" e
            LEFT JOIN "Registrations" r ON r."EventId" = e."Id"
            LEFT JOIN "CheckIns" c ON c."RegistrationId" = r."Id"
            GROUP BY e."Id", e."Name" ORDER BY e."Name", e."Id"
            """;
        await using var connection = new NpgsqlConnection(connectionString);
        return (await connection.QueryAsync<AttendanceRow>(new CommandDefinition(sql,
            new { Registered = 0 }, cancellationToken: ct))).ToList();
    }
}
