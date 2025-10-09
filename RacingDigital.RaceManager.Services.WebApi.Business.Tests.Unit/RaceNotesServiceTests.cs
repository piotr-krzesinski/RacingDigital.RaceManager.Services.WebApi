using AutoMapper;
using FakeItEasy;
using FluentAssertions;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;

namespace RacingDigital.RaceManager.Services.WebApi.Business.Tests.Unit
{
    [TestClass]
    public class RaceNotesServiceTests
    {
        private IRaceNotesRepository _fakeNotesRepository;
        private IMapper _fakeMapper;

        private RaceNotesService _service;

        [TestInitialize]
        public void Initialize()
        {
            _fakeNotesRepository = A.Fake<IRaceNotesRepository>();
            _fakeMapper = A.Fake<IMapper>();

            _service = new RaceNotesService(_fakeNotesRepository, _fakeMapper);
        }

        [TestMethod]
        public async Task GetRaceNotesAsync_ShouldReturnExpected()
        {
            List<RaceNote> data = new List<RaceNote>() { new RaceNote { Content = "foo" } };
            A.CallTo(() => _fakeNotesRepository.GetNotesForRaceResultAsync(1))
                .Returns(data);
            A.CallTo(() => _fakeMapper.Map<IEnumerable<RaceNoteViewModel>>(data))
                .Returns([new RaceNoteViewModel { Content = "foo" }]);

            await _service.GetNotesForRaceResultAsync(1);
        }

        [TestMethod]
        public async Task AddRaceNoteAsync_ShouldCallRepository()
        {
            RaceNoteViewModel model = new RaceNoteViewModel { Id = 1, Content = "foo" };

            RaceNote entity = new RaceNote { RaceResultId = 1, Content = "foo" };

            A.CallTo(() => _fakeMapper.Map<RaceNote>(model))
                .Returns(entity);

            RaceNoteViewModel actual = await _service.AddNoteAsync(1, "foo");

            A.CallTo(() => _fakeNotesRepository.AddAsync(A<RaceNote>.That.Matches(x => x.RaceResultId == 1 && x.Content == "foo")))
                .MustHaveHappenedOnceExactly();
        }

        [TestMethod]
        public async Task DeleteRaceNoteAsync_WhenEntityFound_ShouldCallRepository()
        {
            RaceNote entity = new RaceNote { Id = 1, RaceResultId = 1, Content = "foo" };

            A.CallTo(() => _fakeNotesRepository.GetNoteById(1))
                .Returns(entity);

            await _service.DeleteNoteAsync(1);

            A.CallTo(() => _fakeNotesRepository.Delete(entity))
                .MustHaveHappenedOnceExactly();
        }

        [TestMethod]
        public async Task DeleteRaceNoteAsync_WhenEntityNotFound_ShouldNotCallRepositoryAndThrow()
        {
            A.CallTo(() => _fakeNotesRepository.GetNoteById(1))
                .Returns(default(RaceNote));

            Func<Task> act = async () => await _service.DeleteNoteAsync(1);

            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();

            A.CallTo(() => _fakeNotesRepository.Delete(A<RaceNote>.Ignored))
                .MustNotHaveHappened();
        }
    }
}
