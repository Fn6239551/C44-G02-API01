using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class ProductNotFoundException(int id) : NotFoundExecption($"The Product With Id:{id} is not found")
    {

    }
}
