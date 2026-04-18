using AutoMapper;
using Domain.Entitie;
using WebAPI.DTO;

namespace Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Movie, MovieDto>()
            .ForMember(dest => dest.Year, opt => opt.MapFrom(src => src.Year.Value));
        CreateMap<Movie, MovieDetailsDto>()
            .ForMember(dest => dest.Year, opt => opt.MapFrom(src => src.Year.Value))
            .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src => src.Creator.FullName))
            .ForMember(dest => dest.Screenings, opt => opt.MapFrom(src => src.Screenings))
            .ForMember(dest => dest.Festivals, opt => opt.MapFrom(src => src.FestivalParticipations))
            .ForMember(dest => dest.Ratings, opt => opt.MapFrom(src => src.Ratings));
        CreateMap<Screening, ScreeningDto>();
        CreateMap<FestivalParticipation, FestivalParticipationDto>()
            .ForMember(dest => dest.Year, opt => opt.MapFrom(src => src.Year.Value));
        CreateMap<Rating, RatingDto>()
            .ForMember(dest => dest.Score, opt => opt.MapFrom(src => src.Score.Value))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName));
    }
}