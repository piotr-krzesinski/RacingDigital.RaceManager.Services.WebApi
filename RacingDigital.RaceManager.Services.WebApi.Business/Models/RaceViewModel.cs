namespace RacingDigital.RaceManager.Services.WebApi.Business.Models
{
    public class RaceViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime RaceDate { get; set; }
        public TimeSpan RaceTime { get; set; }
        public string Racecourse { get; set; } = string.Empty;
        public int Distance { get; set; }
        public List<RaceResultViewModel> Results { get; set; } = new();
    }
}
