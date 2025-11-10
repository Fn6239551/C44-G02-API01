using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DTOS.BasketDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persentation.Controllers
{

    public class BasketsController(IServiceManger _serviceManger) : APIBaseController
    {
        //Get Basket
        [HttpGet]
        public async Task<ActionResult<BasketDTO>> GetBasketBy([FromQuery] string Key)
        {
            var basket = await _serviceManger.BasketService.GetBasketAsync(Key);
            return Ok(basket);
        }
        //Create Or Update Basket

        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket([FromBody] BasketDTO basket)
        {
            var createdOrUpdatedBasket = await _serviceManger.BasketService.CreateOrUpdateBasketAsync(basket);
            return Ok(createdOrUpdatedBasket);
        }

        //Delete Basket
        [HttpDelete("{Key}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Key)
        {
            var isDeleted = await _serviceManger.BasketService.DeleteBasketAsync(Key);
            return Ok(isDeleted);

        }

    }
}
