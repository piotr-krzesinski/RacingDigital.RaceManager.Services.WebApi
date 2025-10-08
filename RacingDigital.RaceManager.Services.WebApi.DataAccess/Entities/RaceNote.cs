namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities
{
    /// <summary>
    /// Race note entity
    /// </summary>
    public class RaceNote
    {
        public int Id { get; set; }
        public int RaceResultId { get; set; }
        public RaceResult RaceResult { get; set; } = default!;
        public string Content { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
