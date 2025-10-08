using Microsoft.EntityFrameworkCore;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories
{
    /// <inheritdoc cref="IJockeyRepository"/>
    public class JockeyRepository : IJockeyRepository
    {
        private readonly IAppDbContextFactory _dbContextFactory;

        /// <summary>
        /// Constructor
        /// </summary>
        public JockeyRepository(IAppDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Jockey>> GetAllJockeysAsync()
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            return await context.Jockeys
                .OrderByDescending(n => n.Name)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<Jockey?> GetByIdAsync(int jockeyId)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            return await context.Jockeys.FindAsync(jockeyId)
                ?? throw new ArgumentOutOfRangeException(nameof(jockeyId), "Jockey not found");
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Jockey>> GetRankedJockeysAsync()
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            return await context.Jockeys
                .Where(n => n.Rank > 0)
                .OrderByDescending(n => n.Rank)
                .ThenBy(n => n.Name)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task UpdateJockeyAsync(Jockey entity)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            context.Jockeys.Update(entity);
            await context.SaveChangesAsync();
        }
    }
}