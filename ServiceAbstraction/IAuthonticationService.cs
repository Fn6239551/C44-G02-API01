using Shared.DTOS.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthonticationService
    {
        Task<UserDto> LoginAsync (LoginDtos loginDtos);

        Task<UserDto> RegisterAsync(RegisterDto registerDto);
    }
}
