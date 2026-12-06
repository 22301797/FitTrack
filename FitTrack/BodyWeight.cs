namespace FitTrack
{
    // One body-weight entry. One BodyWeight object = one row in the BodyWeights table.
    public class BodyWeight
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double WeightKg { get; set; }
    }
}
