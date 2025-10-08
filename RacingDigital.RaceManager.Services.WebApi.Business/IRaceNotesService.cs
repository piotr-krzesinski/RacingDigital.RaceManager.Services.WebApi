using RacingDigital.RaceManager.Services.WebApi.Business.Models;

namespace RacingDigital.RaceManager.Services.WebApi.Business
{
    /// <summary>
    /// Defines methods for managing race notes.
    /// </summary>
    public interface IRaceNotesService
    {
        /// <summary>
        /// Gets notes for race result.
        /// </summary>
        Task<IEnumerable<RaceNoteViewModel>> GetNotesForRaceResultAsync(int raceResultId);

        /// <summary>
        /// Updates a note with specified content.
        /// </summary>        
        Task<RaceNoteViewModel?> UpdateNoteAsync(int noteId, string text);

        /// <summary>
        /// Adds a note for race result with specified content.
        /// </summary>
        Task<RaceNoteViewModel> AddNoteAsync(int raceResultId, string content);

        /// <summary>
        /// Gets a note by its ID.
        /// </summary>        
        Task<RaceNoteViewModel?> GetByIdAsync(int noteId);

        /// <summary>
        /// Deletes a note by its ID.
        /// </summary>       
        Task DeleteNoteAsync(int noteId);
    }
}
