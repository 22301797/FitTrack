using System.Globalization;
using Microsoft.Data.Sqlite;

namespace FitTrack
{
    // All SQL lives in this class. The form never writes SQL itself; it only calls these methods.
    public static class DatabaseHelper
    {
        // The database is one file, saved next to FitTrack.exe.
        private static readonly string DatabasePath = Path.Combine(AppContext.BaseDirectory, "fittrack.db");
        private static readonly string ConnectionString = "Data Source=" + DatabasePath;

        // Dates are saved as text like "2026-10-17". In this format, sorting the text also sorts by date.
        private const string DateFormat = "yyyy-MM-dd";

        // Opens a connection to the database file. SQLite creates the file if it does not exist yet.
        private static SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // Creates both tables on the first run. "IF NOT EXISTS" makes it safe to call on every start.
        public static void CreateTables()
        {
            // "using var" closes the connection automatically at the end of the method.
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Workouts (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date        TEXT    NOT NULL,
                    WorkoutName TEXT    NOT NULL,
                    Sets        INTEGER NOT NULL,
                    Reps        INTEGER NOT NULL,
                    WeightKg    REAL    NOT NULL
                );
                CREATE TABLE IF NOT EXISTS BodyWeights (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date     TEXT NOT NULL,
                    WeightKg REAL NOT NULL
                );";
            command.ExecuteNonQuery();
        }

        // ---------------- Workouts ----------------

        // Saves a new workout. The @words are parameters: the values travel separately from the SQL text.
        public static void AddWorkout(Workout workout)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Workouts (Date, WorkoutName, Sets, Reps, WeightKg)
                                    VALUES (@date, @name, @sets, @reps, @weight)";
            AddWorkoutParameters(command, workout);
            command.ExecuteNonQuery();
        }

        // Overwrites an existing workout. The Id tells the database which row to change.
        public static void UpdateWorkout(Workout workout)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE Workouts
                                    SET Date = @date, WorkoutName = @name, Sets = @sets,
                                        Reps = @reps, WeightKg = @weight
                                    WHERE Id = @id";
            AddWorkoutParameters(command, workout);
            command.Parameters.AddWithValue("@id", workout.Id);
            command.ExecuteNonQuery();
        }

        // Fills in the values used by both insert and update, so this code is written only once.
        private static void AddWorkoutParameters(SqliteCommand command, Workout workout)
        {
            command.Parameters.AddWithValue("@date", workout.Date.ToString(DateFormat, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@name", workout.WorkoutName);
            command.Parameters.AddWithValue("@sets", workout.Sets);
            command.Parameters.AddWithValue("@reps", workout.Reps);
            command.Parameters.AddWithValue("@weight", workout.WeightKg);
        }

        // Removes one workout, found by its Id.
        public static void DeleteWorkout(int id)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Workouts WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        // Returns workouts newest first. An empty filter returns all of them;
        // otherwise only workouts whose name contains the filter text (not case sensitive).
        public static List<Workout> GetWorkouts(string nameFilter)
        {
            var workouts = new List<Workout>();

            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT Id, Date, WorkoutName, Sets, Reps, WeightKg
                                    FROM Workouts
                                    WHERE WorkoutName LIKE @filter
                                    ORDER BY Date DESC, Id DESC";
            // % means "any text" in LIKE, so %bench% finds every name that contains "bench".
            command.Parameters.AddWithValue("@filter", "%" + nameFilter + "%");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                workouts.Add(new Workout
                {
                    Id = reader.GetInt32(0),
                    Date = ParseDate(reader.GetString(1)),
                    WorkoutName = reader.GetString(2),
                    Sets = reader.GetInt32(3),
                    Reps = reader.GetInt32(4),
                    WeightKg = reader.GetDouble(5)
                });
            }
            return workouts;
        }

        // ---------------- Body weights ----------------

        // Saves a new body-weight entry.
        public static void AddBodyWeight(BodyWeight bodyWeight)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO BodyWeights (Date, WeightKg) VALUES (@date, @weight)";
            command.Parameters.AddWithValue("@date", bodyWeight.Date.ToString(DateFormat, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@weight", bodyWeight.WeightKg);
            command.ExecuteNonQuery();
        }

        // Removes one body-weight entry, found by its Id.
        public static void DeleteBodyWeight(int id)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM BodyWeights WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        // Returns all body-weight entries, newest first.
        public static List<BodyWeight> GetBodyWeights()
        {
            var bodyWeights = new List<BodyWeight>();

            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Date, WeightKg FROM BodyWeights ORDER BY Date DESC, Id DESC";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                bodyWeights.Add(new BodyWeight
                {
                    Id = reader.GetInt32(0),
                    Date = ParseDate(reader.GetString(1)),
                    WeightKg = reader.GetDouble(2)
                });
            }
            return bodyWeights;
        }

        // Turns the saved text "2026-10-17" back into a DateTime.
        private static DateTime ParseDate(string text)
        {
            return DateTime.ParseExact(text, DateFormat, CultureInfo.InvariantCulture);
        }
    }
}
