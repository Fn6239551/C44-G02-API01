using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class UserNotFoundException(string Email) : NotFoundExecption($"User With Email {Email} Is Not Found")
    {
        
    }
}
