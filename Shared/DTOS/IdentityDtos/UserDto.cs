using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOS.IdentityDtos
{
    public record UserDto
    (string DisplayName, string Token, string Email);
}
