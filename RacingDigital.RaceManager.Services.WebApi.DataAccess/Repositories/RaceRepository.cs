using Microsoft.EntityFrameworkCore;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories
{
    /// <inheritdoc cref="IRaceRepository" />
    public class RaceRepository : IRaceRepository
    {
        private readonly IAppDbContextFactory _dbContextFactory;

        /// <summary>
        /// Constructor
        /// </summary>
        public RaceRepository(IAppDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Race>> GetRecentRacesAsync()
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();

            return await context.Races
                .Include(r => r.Results)
                    .ThenInclude(rr => rr.Jockey)
                .Include(r => r.Results)
                    .ThenInclude(rr => rr.Notes)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<Race?> GetRaceWithResultsAsync(int raceId)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();

            return await context.Races
                .Include(r => r.Results)
                .ThenInclude(rr => rr.Notes)
                .Include(r => r.Results)
                .ThenInclude(rr => rr.Jockey)
                .FirstOrDefaultAsync(r => r.Id == raceId);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<RaceResult>> GetResultsForJockeyAsync(int jockeyId)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();

            return await context.RaceResults
                .Include(r => r.Race)
                .Where(r => r.JockeyId == jockeyId)
                .ToListAsync();
        }
    }
}
