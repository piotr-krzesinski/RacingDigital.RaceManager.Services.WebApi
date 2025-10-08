using AutoMapper;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Entities;

namespace RacingDigital.RaceManager.Services.WebApi.Business.Models
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Race, RaceViewModel>();
            CreateMap<RaceResult, RaceResultViewModel>()
                .ForMember(
                    dest => dest.RaceName,
                    opt => opt.MapFrom(src => src.Race.Name)
                 )
                 .ForMember(
                    dest => dest.JockeyName,
                    opt => opt.MapFrom(src => src.Jockey.Name)
                 )
                 .ForMember(
                    dest => dest.RaceDate,
                    opt => opt.MapFrom(src => src.Race.RaceDate)
                 )
                 .ForMember(
                    dest => dest.RaceTime,
                    opt => opt.MapFrom(src => src.Race.RaceTime)
                 );

            CreateMap<RaceNote, RaceNoteViewModel>();
            CreateMap<Jockey, JockeyViewModel>();

            CreateMap<RaceViewModel, Race>();
            CreateMap<RaceResultViewModel, RaceResult>();
            CreateMap<RaceNoteViewModel, RaceNote>();
            CreateMap<Jockey, JockeyViewModel>();
        }

        protected internal MappingProfile(string profileName) : base(profileName)
        {
        }
    }
}
