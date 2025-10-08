using Microsoft.EntityFrameworkCore;
using RacingDigital.RaceManager.Services.WebApi.DataAccess;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;

namespace RacingDigital.RaceManager.Services.DataAccess.Repositories
{

    /// <inheritdoc cref="IRaceNotesRepository" />
    public class RaceNotesRepository : IRaceNotesRepository
    {
        private readonly IAppDbContextFactory _dbContextFactory;

        /// <summary>
        /// Constructor
        public RaceNotesRepository(IAppDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<RaceNote>> GetNotesForRaceResultAsync(int raceResultId)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            return await context.Notes
                .Where(n => n.RaceResultId == raceResultId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task AddAsync(RaceNote entity)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            await context.Notes.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task Update(RaceNote entity)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            context.Notes.Update(entity);
            await context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task Delete(RaceNote entity)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            context.Notes.Remove(entity);
            await context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task<RaceNote?> GetNoteById(int id)
        {
            await using AppDbContext context = _dbContextFactory.CreateDbContext();
            return await context.Notes.FindAsync(id)
                ?? throw new ArgumentOutOfRangeException(nameof(id), "Race note not found");
        }
    }
}
