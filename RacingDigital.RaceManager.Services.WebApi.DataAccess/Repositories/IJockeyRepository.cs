using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories
{
    /// <summary>
    /// Describes methods for accessing and manipulating Jockey data.
    /// </summary>
    public interface IJockeyRepository
    {
        /// <summary>
        /// Gets all jockeys.
        /// </summary>
        Task<IEnumerable<Jockey>> GetAllJockeysAsync();

        /// <summary>
        /// Gets jockey details.
        /// </summary>
        Task<Jockey?> GetByIdAsync(int jockeyId);

        /// <summary>
        /// Gets ranked jockeys.
        /// </summary>
        Task<IEnumerable<Jockey>> GetRankedJockeysAsync();

        /// <summary>
        /// Updates the jockey.
        /// </summary>
        Task UpdateJockeyAsync(Jockey entity);
    }
}