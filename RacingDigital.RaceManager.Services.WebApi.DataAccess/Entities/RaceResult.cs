namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities
{
    /// <summary>
    /// Race result entity
    /// </summary>
    public class RaceResult
    {
        public int Id { get; set; }
        public int RaceId { get; set; }
        public Race Race { get; set; } = default!;
        public string Horse { get; set; } = default!;
        public int JockeyId { get; set; }
        public Jockey Jockey { get; set; } = default!;
        public string Trainer { get; set; } = default!;
        public int FinishingPosition { get; set; }
        public double DistanceBeaten { get; set; }
        public double TimeBeaten { get; set; }

        public ICollection<RaceNote> Notes { get; set; } = new List<RaceNote>();
    }
}
