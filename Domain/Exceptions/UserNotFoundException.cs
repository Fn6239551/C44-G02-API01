using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class UserNotFoundException : Exception
    {
        public UserNotFoundException(string Email) : base($"User with Email:{Email}Is not found") { }
    }
}
