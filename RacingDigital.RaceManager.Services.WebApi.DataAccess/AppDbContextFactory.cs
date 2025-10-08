using Microsoft.EntityFrameworkCore;
using RacingDigital.RaceManager.Services.WebApi.Shared;

namespace RacingDigital.RaceManager.Services.WebApi.DataAccess
{
    /// <inheritdoc cref="IAppDbContextFactory" />
    public class AppDbContextFactory : IAppDbContextFactory
    {
        private readonly IConfig _config;

        /// <summary>
        /// Constructor
        /// </summary>
        public AppDbContextFactory(IConfig config)
        {
            _config = config;
        }

        /// <inheritdoc />
        public AppDbContext CreateDbContext()
        {
            DbContextOptionsBuilder<AppDbContext> optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(_config.ConnectionString);
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
