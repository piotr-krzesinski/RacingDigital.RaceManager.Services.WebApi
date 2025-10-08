namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities
{
    /// <summary>
    /// Race entity
    /// </summary>
    public class Race
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public DateTime RaceDate { get; set; }
        public TimeSpan RaceTime { get; set; }
        public string Racecourse { get; set; } = default!;
        public int Distance { get; set; }
        public ICollection<RaceResult> Results { get; set; } = new List<RaceResult>();
    }
}
