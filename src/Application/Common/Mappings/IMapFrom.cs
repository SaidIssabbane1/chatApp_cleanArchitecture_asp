using AutoMapper;

namespace EScholar.Application.Common.Mappings;

public interface IMapFrom<T>
{
    void MapFrom(Profile profile) => profile.CreateMap(typeof(T), GetType());
}
