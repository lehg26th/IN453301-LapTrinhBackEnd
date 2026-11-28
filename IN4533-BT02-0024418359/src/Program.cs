using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Port=5433;Database=eduhub;Username=postgres;Password=postgres";

app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId) =>
{
    var list = new List<object>();
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    const string sql = @"
        SELECT r.id, r.member_id, m.full_name, m.email, r.course_id, r.status, r.registered_at
        FROM registrations r
        JOIN members m ON r.member_id = m.id
        WHERE r.course_id = @courseId";

    await using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        list.Add(new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            fullName = reader.GetString(2),
            email = reader.GetString(3),
            courseId = reader.GetInt32(4),
            status = reader.GetString(5),
            registeredAt = reader.GetDateTime(6)
        });
    }

    return Results.Ok(list);
});

app.MapPost("/api/v1/courses/{courseId:int}/registrations", async (int courseId, RegisterRequest req) =>
{
    if (req.MemberId <= 0)
    {
        return Results.BadRequest(new { error = "memberId không hợp lệ" });
    }

    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    try
    {
        const string insertSql = @"
            INSERT INTO registrations (member_id, course_id, status)
            VALUES (@memberId, @courseId, 'pending')
            RETURNING id, member_id, course_id, status;";

        await using var cmd = new NpgsqlCommand(insertSql, conn);
        cmd.Parameters.AddWithValue("memberId", req.MemberId);
        cmd.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var result = new
            {
                id = reader.GetInt32(0),
                memberId = reader.GetInt32(1),
                courseId = reader.GetInt32(2),
                status = reader.GetString(3)
            };
            return Results.Created($"/api/v1/registrations/{result.id}", result);
        }

        return Results.StatusCode(500);
    }
    catch (PostgresException ex) when (ex.SqlState == "23505")
    {
        return Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Conflict",
            detail: $"Thành viên ID {req.MemberId} đã đăng ký khoá học ID {courseId} trước đó.",
            type: "https://tools.ietf.org/html/rfc9110#section-15.5.10",
            instance: $"/api/v1/courses/{courseId}/registrations"
        );
    }
});

app.MapPatch("/api/v1/registrations/{id:int}/status", async (int id, UpdateStatusRequest req) =>
{
    var validStatuses = new[] { "pending", "confirmed", "cancelled" };
    if (string.IsNullOrWhiteSpace(req.Status) || !validStatuses.Contains(req.Status.ToLower()))
    {
        return Results.BadRequest(new { error = "status không hợp lệ" });
    }

    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    const string updateSql = @"
        UPDATE registrations
        SET status = @status
        WHERE id = @id
        RETURNING id, member_id, course_id, status;";

    await using var cmd = new NpgsqlCommand(updateSql, conn);
    cmd.Parameters.AddWithValue("status", req.Status.ToLower());
    cmd.Parameters.AddWithValue("id", id);

    await using var reader = await cmd.ExecuteReaderAsync();
    if (await reader.ReadAsync())
    {
        return Results.Ok(new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            courseId = reader.GetInt32(2),
            status = reader.GetString(3)
        });
    }

    return Results.NotFound(new { error = $"Không tìm thấy phiếu đăng ký ID {id}" });
});

app.Run("http://localhost:5000");

public record RegisterRequest(int MemberId);
public record UpdateStatusRequest(string Status);
