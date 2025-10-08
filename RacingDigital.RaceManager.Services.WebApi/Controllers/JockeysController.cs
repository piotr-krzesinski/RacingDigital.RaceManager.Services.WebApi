using Microsoft.AspNetCore.Mvc;
using RacingDigital.RaceManager.Services.WebApi.Business;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.Models;

namespace RacingDigital.RaceManager.Services.WebApi.Controllers
{
    /// <summary>
    /// Jockeys API controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class JockeysController : ControllerBase
    {
        private readonly IJockeyService _jockeyService;

        public JockeysController(IJockeyService jockeyService)
        {
            _jockeyService = jockeyService;
        }

        /// <summary>
        /// Get all ranked jockeys
        /// </summary>
        [HttpGet("ranked")]
        public async Task<IActionResult> Get()
        {
            IEnumerable<JockeyViewModel> jockeys = await _jockeyService.GetRankedJockeysAsync();

            return Ok(jockeys);
        }

        /// <summary>
        /// Get jockey details
        /// </summary>
        [HttpGet("{jockeyId}")]
        public async Task<IActionResult> GetById(int jockeyId)
        {
            JockeyViewModel? jockey = await _jockeyService.GetByIdAsync(jockeyId);

            if (jockey == null)
            {
                return NotFound();
            }

            return Ok(jockey);
        }

        /// <summary>
        /// Update a jockey's rank
        /// </summary>        
        [HttpPut("{id:int}/rank")]
        public async Task<IActionResult> UpdateRank(int id, [FromBody] UpdateJockeyRankRequest request)
        {
            if (request == null)
            {
                return BadRequest("Missing request body");
            }

            await _jockeyService.RankJockeyAsync(id, request.Rank);

            return Ok();
        }

        /// <summary>
        /// Get all jockeys
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllJockeys()
        {
            IEnumerable<JockeyViewModel> jockeys = await _jockeyService.GetAllJockeysAsync();
            return Ok(jockeys);
        }
    }
}
