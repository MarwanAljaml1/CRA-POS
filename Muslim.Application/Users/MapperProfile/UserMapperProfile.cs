using Muslim.Domain.Encryption;
using Muslim.Domain.IdName;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;

namespace Muslim.Application.Users.MapperProfile;

public class UserMapperProfile : Profile
{
    public UserMapperProfile()
    {
        CreateMap<LoginDto, User>()
            .ForMember(dest => dest.DeviceId, opt => opt.MapFrom(src => GetDeviceId()))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password.Sha256Hash()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.ToLower()))
            .ReverseMap();

        CreateMap<RegisterDto, User>()
            .ForMember(dest => dest.DeviceId, opt => opt.MapFrom(src => GetDeviceId()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ApprovalStatus.Pending))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => "-----------"))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.ToLower()))
            .ReverseMap();

        CreateMap<CreateUserDto, User>()
            .ForMember(dest => dest.DeviceId, opt => opt.MapFrom(_ => GetDeviceId()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => ApprovalStatus.Pending))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => "-----------"))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.ToLower()))
            .ReverseMap();

        CreateMap<User, ListUserDto>().ReverseMap();


        CreateMap<D365RejesterUserResponce, User>()
            .ForMember(dest => dest.BusinessUserId, opt => opt.MapFrom(src => src.UserId))
            .ReverseMap();

        CreateMap<RegisterDto, D365RejesterUserRequest>()
            .ForMember(dest => dest.DeviceId, opt => opt.MapFrom(_ => GetDeviceId()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.ToLower()))
            .ReverseMap();

        CreateMap<User, D365CheckApproval>().ReverseMap();

        CreateMap<User, IdNameDto>().ReverseMap();

        CreateMap<User, User>().ReverseMap();
    }

    public static string GetDeviceId()
    {
        ICustomCurrentUser currentUser = null!;
        currentUser = currentUser.Inject()!;

        return currentUser.DeviceId;
    }
}
