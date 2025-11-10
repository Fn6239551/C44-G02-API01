using AutoMapper;
using Domain.Contracts;
using Domain.Entities.OrderModule;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Shared.DTOS.BasketDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Dtos.OrderModule;
using Stripe;
using ProductEntity = Domain.Entities.ProductModule.Product;

namespace Service
{
    public class PaymentService(IConfiguration _configuration, IBasketRepository _basketRepository, IUnitOfWork _unitOfWork, IMapper mapper) : IPaymentService
    {
        public async Task<BasketDTO> CreateOrUpdatePaymentIntentAsync(string BasketId)
        {
            //Configure Stripe:Install Package Stripe
            StripeConfiguration.ApiKey = _configuration["StripeSettings:Secretkey"];
            // Get Basket By BasketId
            var Basket = await _basketRepository.GetBasketAsync(BasketId)
                  ?? throw new BasketNotFoundExecption(BasketId);
            //Get Amount - Get Product + Delivery Method Cost
            var ProductRepo = _unitOfWork.GetRepository<ProductEntity, int>();
            foreach (var item in Basket.Items)
            {
                var Product = await ProductRepo.GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);
                item.Price = Product.Price;

            }
            //Delivery
            ArgumentNullException.ThrowIfNull(Basket.DeliveryMethodId);

            var DeliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(Basket.DeliveryMethodId.Value)
                ?? throw new DeliveryMethodNotFoundException(Basket.DeliveryMethodId.Value);


            Basket.ShippingPrice = DeliveryMethod.Cost;
            var BasketAmount = (long)(Basket.Items.Sum(items => items.Quantity * items.Price) + DeliveryMethod.Cost) * 100;

            //Create PaymentIntent [Create - Update]
            var PaymentService = new PaymentIntentService()
                ;
            if (Basket.PaymentIntentId is null)//Create
            {
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = BasketAmount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]

                };
                var PaymentIntent = await PaymentService.CreateAsync(options);
                Basket.PaymentIntentId = PaymentIntent.Id;
                Basket.ClientSecret = PaymentIntent.ClientSecret;

            }

            else
            {
                //Update
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = BasketAmount
                };
                await PaymentService.UpdateAsync(Basket.PaymentIntentId, options);

            }

            await _basketRepository.CreateOrUpdateBasketAsync(Basket);
            return mapper.Map<BasketDTO>(Basket);
        }
    }
}
