using AutoMapper;
using Domain.Contracts;
using Domain.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ServiceManger(IUnitOfWork unitOfWork ,IMapper mapper,IBasketRepository basketRepository,UserManager<ApplicationUser > _userManager,SignInManager<ApplicationUser> _signInManager,IConfiguration _configuration,RoleManager<IdentityRole> _roleManager) : IServiceManger
    {
        private readonly Lazy<IProductService> _lazyProductService = new Lazy<IProductService>(()=>new ProductService(unitOfWork,mapper));

        private readonly Lazy<IBasketService> _lazyBasketService = new Lazy<IBasketService>(() => new BasketService(basketRepository, mapper));
        private readonly Lazy<IAuthonticationService> _lazyAuthuenticationService = new Lazy<IAuthonticationService>(() => new AuthenticationService(_userManager,_signInManager,_configuration,_roleManager));
        public IProductService ProductService =>_lazyProductService.Value;

        public IBasketService BasketService => _lazyBasketService.Value;

        public IAuthonticationService AuthonticationService => _lazyAuthuenticationService.Value;
    }
}
