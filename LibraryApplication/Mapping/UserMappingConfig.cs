using LibraryApplication.DTOs.UserDtos;
using LibraryDomain.Entities;
using Mapster;

namespace LibraryApplication.Mapping;

public class UserMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserDto>()
            .Map(d => d.Role, s => s.Role.ToString());   // enum → نص
    }
}