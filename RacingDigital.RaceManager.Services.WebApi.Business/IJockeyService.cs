using RacingDigital.RaceManager.Services.WebApi.Business.Models;

namespace RacingDigital.RaceManager.Services.WebApi.Business
{
    /// <summary>
    /// Defines methods for managing jockey rankings.
    /// </summary>
    public interface IJockeyService
    {
        /// <summary>
        /// Gets a list of ranked jockeys.
        /// </summary>
        Task<IEnumerable<JockeyViewModel>> GetRankedJockeysAsync();

        /// <summary>
        /// Gets a list of all jockeys.
        /// </summary>
        Task<IEnumerable<JockeyViewModel>> GetAllJockeysAsync();

        /// <summary>
        /// Gets jockey details.
        /// </summary>
        Task<JockeyViewModel?> GetByIdAsync(int jockeyId);

        /// <summary>
        /// Ranks a jockey with the specified rank.
        /// </summary>
        Task RankJockeyAsync(int jockeyId, int rank);
    }
}
