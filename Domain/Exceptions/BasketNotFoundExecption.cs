using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class BasketNotFoundExecption(string Id):NotFoundExecption($"Basket with id:{Id} was not found.")
    {
    }
}
