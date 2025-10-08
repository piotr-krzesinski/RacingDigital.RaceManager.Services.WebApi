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
    }
}
