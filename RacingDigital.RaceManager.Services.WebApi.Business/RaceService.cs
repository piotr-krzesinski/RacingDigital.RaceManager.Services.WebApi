using AutoMapper;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;

namespace RacingDigital.RaceManager.Services.WebApi.Business
{
    /// <inheritdoc cref="IRaceService"/>
    public class RaceService : IRaceService
    {
        private readonly IRaceRepository _raceRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor
        /// </summary>
        public RaceService(IRaceRepository raceRepository, IMapper mapper)
        {
            _raceRepository = raceRepository;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<RaceViewModel>> GetRecentRacesAsync()
        {
            IEnumerable<Race> races = await _raceRepository.GetRecentRacesAsync();
            return _mapper.Map<IEnumerable<RaceViewModel>>(races);
        }

        /// <inheritdoc />
        public async Task<RaceViewModel?> GetRaceWithResultsAsync(int raceId)
        {
            Race? race = await _raceRepository.GetRaceWithResultsAsync(raceId);
            return _mapper.Map<RaceViewModel?>(race);
        }

        public async Task<IEnumerable<RaceResultViewModel>> GetJockeyRacesAsync(int id)
        {
            IEnumerable<RaceResult> raceResults = await _raceRepository.GetResultsForJockeyAsync(id);

            return _mapper.Map<IEnumerable<RaceResultViewModel>>(raceResults);
        }
    }
}
