namespace RacingDigital.RaceManager.Services.WebApi.Business.Models
{
    public class RaceNoteViewModel
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
