namespace RacingDigital.RaceManager.Services.WebApi.Shared
{
    /// <summary>
    /// Configuration interface
    /// </summary>
    public interface IConfig
    {
        /// <summary>
        /// Connection String
        /// </summary>
        string ConnectionString { get; }
    }
}
