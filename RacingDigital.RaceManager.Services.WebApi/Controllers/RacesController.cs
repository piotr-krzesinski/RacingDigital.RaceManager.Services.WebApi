using Microsoft.AspNetCore.Mvc;
using RacingDigital.RaceManager.Services.WebApi.Business;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;

namespace RacingDigital.RaceManager.Services.WebApi.Controllers
{
    /// <summary>
    /// Races API controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RacesController : ControllerBase
    {
        private readonly IRaceService _raceService;

        /// <summary>
        /// Constructor
        /// </summary>
        public RacesController(IRaceService raceService)
        {
            _raceService = raceService;
        }

        /// <summary>
        /// Get latest races
        /// </summary>
        [HttpGet("latest")]
        public async Task<IActionResult> Get()
        {
            IEnumerable<RaceViewModel> races = await _raceService.GetRecentRacesAsync();

            return Ok(races);
        }

        /// <summary>
        /// Get races for a specific jockey
        /// </summary>
        [HttpGet("by-jockey/{id:int}")]
        public async Task<IActionResult> GetForJockey(int id)
        {
            IEnumerable<RaceResultViewModel> races = await _raceService.GetJockeyRacesAsync(id);

            return Ok(races);
        }

        /// <summary>
        /// Get race details along with its results
        /// </summary>
        [HttpGet("{raceId}")]
        public async Task<IActionResult> GetRaceDetails(int raceId)
        {
            RaceViewModel? race = await _raceService.GetRaceWithResultsAsync(raceId);

            if (race == null)
            {
                return NotFound();
            }

            return Ok(race);
        }
    }
}
