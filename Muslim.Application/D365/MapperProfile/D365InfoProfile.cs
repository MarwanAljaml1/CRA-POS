using Muslim.Domain.D365;
using Muslim.Domain.D365.Dtos;

namespace Muslim.Application.D365.MapperProfile;

public class D365InfoProfile : Profile
{
    public D365InfoProfile()
    {
        CreateMap<D365Info, D365InfoDto>().ReverseMap();
    }
}
