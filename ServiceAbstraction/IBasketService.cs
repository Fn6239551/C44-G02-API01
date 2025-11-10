using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IBasketService
    {
        Task<Shared.DTOS.BasketDTOS.BasketDTO?> GetBasketAsync(string Key);
        Task<Shared.DTOS.BasketDTOS.BasketDTO> CreateOrUpdateBasketAsync(Shared.DTOS.BasketDTOS.BasketDTO basket);
        Task<bool> DeleteBasketAsync(string Key);
    }
}
