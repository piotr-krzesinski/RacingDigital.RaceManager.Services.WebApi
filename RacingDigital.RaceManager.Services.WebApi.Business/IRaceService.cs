using RacingDigital.RaceManager.Services.WebApi.Business.Models;

namespace RacingDigital.RaceManager.Services.WebApi.Business
{
    /// <summary>
    /// Defines methods for managing races
    /// </summary>
    public interface IRaceService
    {
        /// <summary>
        /// Gets a list of recent races.
        /// </summary>
        Task<IEnumerable<RaceViewModel>> GetRecentRacesAsync();

        /// <summary>
        /// Gets race details along with its results by race ID. 
        /// </summary>
        Task<RaceViewModel?> GetRaceWithResultsAsync(int raceId);

        /// <summary>
        /// Gets collection of race results for a given jockey ID.
        /// </summary>      
        Task<IEnumerable<RaceResultViewModel>> GetJockeyRacesAsync(int id);
    }
}
