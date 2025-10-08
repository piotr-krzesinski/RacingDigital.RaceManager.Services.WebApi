namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities
{
    /// <summary>
    /// Jockey entity
    /// </summary>
    public class Jockey
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Rank { get; set; } = 0;

        public ICollection<RaceResult> RaceResults { get; set; } = new List<RaceResult>();
    }
}
