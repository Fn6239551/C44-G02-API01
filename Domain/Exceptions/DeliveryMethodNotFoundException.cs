using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public sealed class DeliveryMethodNotFoundException(int id) : NotFoundExecption($"No Delivery Method Was Found For This Id")
    {
    }
}
