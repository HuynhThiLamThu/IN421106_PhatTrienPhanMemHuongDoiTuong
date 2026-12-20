using EduHub.Application;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController, Route("api/reports")]
public class ReportsController(IAttendanceReader reader) : ControllerBase
{
    [HttpGet("attendance")]
    public async Task<IReadOnlyList<AttendanceRow>> Attendance(CancellationToken ct) => await reader.ReadAsync(ct);

    [HttpGet("attendance.csv")]
    public async Task<IActionResult> Csv(CancellationToken ct)
        => File(System.Text.Encoding.UTF8.GetBytes(new CsvAttendanceFormatter().Format(await reader.ReadAsync(ct))),
            "text/csv", "attendance.csv");
}
