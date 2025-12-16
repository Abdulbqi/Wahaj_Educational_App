using AutoMapper;
using Wahaj_Educational_App.Data.Dtos.User;
using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Helpers;

public class UserMappingProfile : Profile

{
    public UserMappingProfile()
    {
        // AppUser → UserDto
        CreateMap<AppUser, UserDto>();
        

        // RegisterForm → AppUser
        CreateMap<RegisterForm, AppUser>()
            .ForMember(dest => dest.Password, opt => opt.Ignore()); // سيتم توليدها في الـ service

        // UpdateUserForm → AppUser
        CreateMap<UpdateUserForm, AppUser>()
            .ForAllMembers(opt => opt.Condition((src, dest, val) => val != null));

        // CreateAdminForm → AppUser
        CreateMap<CreateAdminForm, AppUser>()
            .ForMember(dest => dest.Password, opt => opt.Ignore());
    }
}


