namespace RacingDigital.RaceManager.Services.WebApi.Business.Models
{
    public class RaceResultViewModel
    {
        public int Id { get; set; }
        public string Horse { get; set; } = string.Empty;
        public int JockeyId { get; set; }
        public string JockeyName { get; set; } = default!;
        public int RaceId { get; set; }
        public string RaceName { get; set; } = string.Empty;
        public DateTime RaceDate { get; set; }
        public TimeSpan RaceTime { get; set; }
        public string Trainer { get; set; } = string.Empty;
        public int FinishingPosition { get; set; }
        public double DistanceBeaten { get; set; }
        public double TimeBeaten { get; set; }
        public List<RaceNoteViewModel> Notes { get; set; } = new();
    }
}
