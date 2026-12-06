namespace FitTrack
{
    // One saved workout. One Workout object = one row in the Workouts table.
    public class Workout
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string WorkoutName { get; set; } = "";
        public int Sets { get; set; }
        public int Reps { get; set; }
        public double WeightKg { get; set; }
    }
}
