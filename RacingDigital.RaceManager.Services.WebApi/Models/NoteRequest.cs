namespace RacingDigital.RaceManager.Services.WebApi.Models
{
    /// <summary>
    /// Create note request model
    /// </summary>
    public class CreateRaceNoteRequest
    {
        public int RaceResultId { get; set; }
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// Update note request model
    /// </summary>
    public class UpdateRaceNoteRequest
    {
        public string Content { get; set; } = string.Empty;
    }
}
