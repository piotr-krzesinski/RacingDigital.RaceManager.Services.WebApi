using Microsoft.AspNetCore.Mvc;
using RacingDigital.RaceManager.Services.WebApi.Business;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.Models;

namespace RacingDigital.RaceManager.Services.WebApi.Controllers
{
    /// <summary>
    /// Race Notes API controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RaceNotesController : ControllerBase
    {
        private readonly IRaceNotesService _notesService;

        /// <summary>
        /// Constructor
        /// </summary>        
        public RaceNotesController(IRaceNotesService notesService)
        {
            _notesService = notesService;
        }

        /// <summary>
        /// Add new race note
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddNote([FromBody] CreateRaceNoteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest("Text cannot be empty.");
            }

            RaceNoteViewModel note = await _notesService.AddNoteAsync(request.RaceResultId, request.Content);

            return CreatedAtAction(nameof(GetNoteById), new { id = note.Id }, note);
        }

        /// <summary>
        /// Update existing race note
        /// </summary>        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, [FromBody] UpdateRaceNoteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest("Text cannot be empty.");
            }

            RaceNoteViewModel? updated = await _notesService.UpdateNoteAsync(id, request.Content);

            if (updated == null)
            {
                return NotFound();
            }

            return Ok(updated);
        }

        /// <summary>
        /// Get note by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNoteById(int id)
        {
            RaceNoteViewModel? note = await _notesService.GetByIdAsync(id);

            if (note == null)
            {
                return NotFound();
            }

            return Ok(note);
        }

        /// <summary>
        /// Delete note by ID
        /// </summary>       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            await _notesService.DeleteNoteAsync(id);

            return NoContent();
        }
    }
}
