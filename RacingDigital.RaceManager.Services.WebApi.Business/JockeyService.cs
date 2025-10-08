using AutoMapper;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;

namespace RacingDigital.RaceManager.Services.WebApi.Business
{
    /// <inheritdoc cref="IJockeyService"/>/>
    public class JockeyService : IJockeyService
    {
        private readonly IJockeyRepository _jockeyRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor
        /// </summary>
        public JockeyService(IJockeyRepository jockeyRepository, IMapper mapper)
        {
            _jockeyRepository = jockeyRepository;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<JockeyViewModel>> GetRankedJockeysAsync()
        {
            IEnumerable<Jockey> jockeys = await _jockeyRepository.GetRankedJockeysAsync();
            return _mapper.Map<IEnumerable<JockeyViewModel>>(jockeys);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<JockeyViewModel>> GetAllJockeysAsync()
        {
            IEnumerable<Jockey> jockeys = await _jockeyRepository.GetAllJockeysAsync();
            return _mapper.Map<IEnumerable<JockeyViewModel>>(jockeys);
        }

        /// <inheritdoc />
        public async Task RankJockeyAsync(int jockeyId, int rank)
        {
            Jockey? existing = await _jockeyRepository.GetByIdAsync(jockeyId);

            if (existing != null)
            {
                existing.Rank = rank;
                await _jockeyRepository.UpdateJockeyAsync(existing);
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(jockeyId), "Jockey not found");
            }
        }

        /// <inheritdoc />
        public async Task<JockeyViewModel?> GetByIdAsync(int jockeyId)
        {
            Jockey? existing = await _jockeyRepository.GetByIdAsync(jockeyId);

            return existing != null
                ? _mapper.Map<JockeyViewModel>(existing)
                : throw new ArgumentOutOfRangeException(nameof(jockeyId), "Jockey not found");
        }
    }
}
