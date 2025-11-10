using Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class orderWithPaymentIntentIdSpecifications : BaseSpecification<Order, Guid>
    {
        public orderWithPaymentIntentIdSpecifications(string paymentIntentId)
     : base(o => o.PaymentIntentId == paymentIntentId)
        {
        }


    }
}
