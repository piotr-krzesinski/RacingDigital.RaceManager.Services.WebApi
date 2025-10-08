using Microsoft.Extensions.Configuration;

namespace RacingDigital.RaceManager.Services.WebApi.Shared
{
    /// <inheritdoc cref="IConfiguration"/>
    public class AppConfig : IConfig
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor
        /// </summary>
        public AppConfig(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <inheritdoc />
        public string ConnectionString =>
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not configured.");
    }

}
