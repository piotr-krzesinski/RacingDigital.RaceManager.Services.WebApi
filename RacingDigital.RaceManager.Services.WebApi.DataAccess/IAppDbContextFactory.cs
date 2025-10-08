namespace RacingDigital.RaceManager.Services.WebApi.DataAccess
{
    /// <summary>
    /// Describes a factory for creating <see cref="AppDbContext"/> instances
    /// </summary>
    public interface IAppDbContextFactory
    {
        /// <summary>
        /// Creates a new instance of <see cref="AppDbContext"/>
        /// </summary>
        /// <returns></returns>
        AppDbContext CreateDbContext();
    }
}
