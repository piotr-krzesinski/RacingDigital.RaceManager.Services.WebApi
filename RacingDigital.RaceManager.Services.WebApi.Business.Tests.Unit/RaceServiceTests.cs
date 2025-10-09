using AutoMapper;
using FakeItEasy;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;

namespace RacingDigital.RaceManager.Services.WebApi.Business.Tests.Unit
{
    [TestClass]
    public class RaceServiceTests
    {
        private IRaceRepository _fakeRaceRepository;
        private IMapper _fakeMapper;

        private RaceService _service;

        [TestInitialize]
        public void Initialize()
        {
            _fakeRaceRepository = A.Fake<IRaceRepository>();
            _fakeMapper = A.Fake<IMapper>();

            _service = new RaceService(_fakeRaceRepository, _fakeMapper);
        }

        [TestMethod]
        public async Task GetRecentRacesAsync_ShouldReturnExpected()
        {
            List<Race> data = new List<Race>() { new Race { Name = "foo" } };

            A.CallTo(() => _fakeRaceRepository.GetRecentRacesAsync())
                .Returns(data);

            A.CallTo(() => _fakeMapper.Map<IEnumerable<RaceViewModel>>(data))
                .Returns([new RaceViewModel { Name = "foo" }]);

            IEnumerable<RaceViewModel> actual = await _service.GetRecentRacesAsync();

            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count());
        }

        [TestMethod]
        public async Task GetRaceWithResultsAsync_ShouldReturnExpected()
        {
            List<RaceResult> expectedResults = new List<RaceResult>
            {
                new RaceResult {  FinishingPosition= 1, Jockey = new Jockey { Name = "Jockey1" } },
                new RaceResult {  FinishingPosition = 2, Jockey = new Jockey { Name = "Jockey2" } }
            };

            Race expected = new Race { Name = "foo", Results = expectedResults };

            A.CallTo(() => _fakeMapper.Map<IEnumerable<RaceViewModel>>(expected))
                .Returns([new RaceViewModel { Name = "foo" }]);

            A.CallTo(() => _fakeRaceRepository.GetRaceWithResultsAsync(1))
               .Returns(expected);

            await _service.GetRaceWithResultsAsync(1);
        }

        [TestMethod]
        public async Task GetJockeyRacesAsync_ShouldReturnExpected()
        {
            List<RaceResult> data = new List<RaceResult>
            {
                new RaceResult {  FinishingPosition= 1, Jockey = new Jockey { Id = 123, Name = "Jockey1" } }
            };

            List<RaceResultViewModel> expected = new List<RaceResultViewModel>
            {
                new RaceResultViewModel { JockeyId = 123, FinishingPosition = 1 }
            };


            A.CallTo(() => _fakeMapper.Map<IEnumerable<RaceResultViewModel>>(data))
                .Returns(expected);

            A.CallTo(() => _fakeRaceRepository.GetResultsForJockeyAsync(1))
               .Returns(data);

            IEnumerable<RaceResultViewModel> actual = await _service.GetJockeyRacesAsync(1);

            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count());
        }
    }
}
