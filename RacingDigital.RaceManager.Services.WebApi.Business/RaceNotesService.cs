using AutoMapper;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;

namespace RacingDigital.RaceManager.Services.WebApi.Business
{
    /// <inheritdoc cref="IRaceNotesService"/>
    public class RaceNotesService : IRaceNotesService
    {
        private readonly IRaceNotesRepository _notesRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor
        /// </summary>
        public RaceNotesService(IRaceNotesRepository notesRepository, IMapper mapper)
        {
            _notesRepository = notesRepository;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<RaceNoteViewModel>> GetNotesForRaceResultAsync(int raceResultId)
        {
            IEnumerable<RaceNote> notes = await _notesRepository.GetNotesForRaceResultAsync(raceResultId);
            return _mapper.Map<IEnumerable<RaceNoteViewModel>>(notes);
        }

        /// <inheritdoc />
        public async Task Add(int raceResultId, int noteId, string content)
        {
            if (noteId > 0)
            {
                RaceNote? existing = await _notesRepository.GetNoteById(noteId);
                if (existing != null)
                {
                    existing.Content = content;
                    existing.CreatedAt = DateTime.UtcNow;
                    await _notesRepository.Update(existing);
                    return;
                }
                throw new ArgumentOutOfRangeException(nameof(noteId), "Note not found");
            }
        }

        /// <inheritdoc />
        public async Task<RaceNoteViewModel> AddNoteAsync(int raceResultId, string content)
        {
            RaceNote note = new RaceNote
            {
                RaceResultId = raceResultId,
                Content = content,
                CreatedAt = DateTime.UtcNow
            };

            await _notesRepository.AddAsync(note);

            return _mapper.Map<RaceNoteViewModel>(note);
        }

        /// <inheritdoc />
        public async Task<RaceNoteViewModel?> UpdateNoteAsync(int noteId, string text)
        {
            RaceNote? existing = await _notesRepository.GetNoteById(noteId);

            if (existing == null)
            {
                throw new ArgumentOutOfRangeException(nameof(noteId), "Note not found");
            }

            existing.Content = text;
            existing.CreatedAt = DateTime.UtcNow;

            await _notesRepository.Update(existing);

            return _mapper.Map<RaceNoteViewModel>(existing);
        }

        /// <inheritdoc />
        public async Task DeleteNoteAsync(int noteId)
        {
            RaceNote? existing = await _notesRepository.GetNoteById(noteId);

            if (existing == null)
            {
                throw new ArgumentOutOfRangeException(nameof(noteId), "Note not found");
            }

            await _notesRepository.Delete(existing);
        }

        /// <inheritdoc />
        public async Task<RaceNoteViewModel?> GetByIdAsync(int noteId)
        {
            RaceNote? existing = await _notesRepository.GetNoteById(noteId);

            if (existing == null)
            {
                throw new ArgumentOutOfRangeException(nameof(noteId), "Note not found");
            }

            return _mapper.Map<RaceNoteViewModel>(existing);
        }
    }
}
