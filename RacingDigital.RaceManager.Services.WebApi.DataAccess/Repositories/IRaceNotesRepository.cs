using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories
{
    /// <summary>
    /// Describes methods for managing race notes
    /// </summary>
    public interface IRaceNotesRepository
    {
        /// <summary>
        /// Gets a note by its ID
        /// </summary>
        Task<RaceNote?> GetNoteById(int id);

        /// <summary>
        /// Adds a note
        /// </summary>
        Task AddAsync(RaceNote entity);

        /// <summary>
        /// Deletes a note
        /// </summary>
        Task Delete(RaceNote entity);

        /// <summary>
        /// Gets notes for given result ID
        /// </summary>
        Task<IEnumerable<RaceNote>> GetNotesForRaceResultAsync(int raceResultId);

        /// <summary>
        /// Updates a note
        /// </summary>
        Task Update(RaceNote entity);
    }
}