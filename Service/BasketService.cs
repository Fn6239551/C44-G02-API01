using AutoMapper;
using Domain.Contracts;
using Domain.Entities.BasketModule;
using Domain.Exceptions;
using ServiceAbstraction;
using Shared.DTOS.BasketDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BasketService(IBasketRepository _basketRepository, IMapper _mapper) : IBasketService
    {
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var basketEntity = _mapper.Map<BasketDTO, CustomerBasket>(basket);
            var createdOrUpdatedBasket =await  _basketRepository.CreateOrUpdateBasketAsync(basketEntity);
          if (createdOrUpdatedBasket != null) {
                                return await GetBasketAsync(basket.Id) ;
            }
            else
            {
                throw new Exception("Failed to create or update basket.");
            }

        }

        public async Task<bool> DeleteBasketAsync(string Key)
        => await _basketRepository.DeleteBasketAsync(Key);

        public async Task<BasketDTO?> GetBasketAsync(string Key)
        {
            var basket =await  _basketRepository.GetBasketAsync(Key);
            if(basket is not null)
            {
                return _mapper.Map<CustomerBasket ,BasketDTO>(basket);
            }
            else
            {
                throw new BasketNotFoundExecption(Key);

            }

        }
    }
}
