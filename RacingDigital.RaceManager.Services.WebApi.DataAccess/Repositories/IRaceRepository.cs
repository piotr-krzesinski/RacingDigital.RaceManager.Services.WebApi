using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories
{
    /// <summary>
    /// Describes methods for managing racess
    /// </summary>
    public interface IRaceRepository
    {
        /// <summary>
        /// Gets a list of recent races
        /// </summary>
        Task<IEnumerable<Race>> GetRecentRacesAsync();

        /// <summary>
        /// Gets race details along with its results
        /// </summary>
        Task<Race?> GetRaceWithResultsAsync(int raceId);

        /// <summary>
        /// Gets collection of race results for a given jockey ID.
        /// </summary>       
        Task<IEnumerable<RaceResult>> GetResultsForJockeyAsync(int jockeyId);
    }
}
