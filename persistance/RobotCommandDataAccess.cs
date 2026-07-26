using Npgsql;

namespace robot_controller_api.Persistence;

public static class RobotCommandDataAccess
{
    private const string CONNECTION_STRING =
        "Host=localhost;Username=postgres;Password=Postgres123;Database=sit331";

    public static List<RobotCommand> GetRobotCommands()
    {
        var robotCommands = new List<RobotCommand>();

        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT * FROM robotcommand ORDER BY id", conn);

        using var dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            var robotCommand = new RobotCommand(
                (int)dr["id"],
                (string)dr["name"],
                (bool)dr["ismovecommand"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );

            robotCommands.Add(robotCommand);
        }

        return robotCommands;
    }

    public static RobotCommand? GetRobotCommandById(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            "SELECT * FROM robotcommand WHERE id = @id", conn);

        cmd.Parameters.AddWithValue("id", id);

        using var dr = cmd.ExecuteReader();

        if (dr.Read())
        {
            return new RobotCommand(
                (int)dr["id"],
                (string)dr["name"],
                (bool)dr["ismovecommand"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
        }

        return null;
    }

    public static RobotCommand AddRobotCommand(RobotCommand command)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"INSERT INTO robotcommand
            (name, description, ismovecommand, createddate, modifieddate)
            VALUES
            (@name, @description, @ismovecommand, @createddate, @modifieddate)
            RETURNING id", conn);

        cmd.Parameters.AddWithValue("name", command.Name);
        cmd.Parameters.AddWithValue("description",
            (object?)command.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("ismovecommand",
            command.IsMoveCommand);
        cmd.Parameters.AddWithValue("createddate",
            DateTime.Now);
        cmd.Parameters.AddWithValue("modifieddate",
            DateTime.Now);

        var newId = (int)cmd.ExecuteScalar()!;

        return GetRobotCommandById(newId)!;
    }

    public static void UpdateRobotCommand(int id, RobotCommand command)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"UPDATE robotcommand
            SET name = @name,
                description = @description,
                ismovecommand = @ismovecommand,
                modifieddate = @modifieddate
            WHERE id = @id", conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("name", command.Name);
        cmd.Parameters.AddWithValue("description",
            (object?)command.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("ismovecommand",
            command.IsMoveCommand);
        cmd.Parameters.AddWithValue("modifieddate",
            DateTime.Now);

        cmd.ExecuteNonQuery();
    }

    public static void DeleteRobotCommand(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            "DELETE FROM robotcommand WHERE id = @id", conn);

        cmd.Parameters.AddWithValue("id", id);

        cmd.ExecuteNonQuery();
    }
}