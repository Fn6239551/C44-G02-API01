using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductService: IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
           
            var Repo = _unitOfWork.GetRepository<ProductBrand, int>();
            var Brands =await Repo.GetAllAsync(false);
           return _mapper.Map<IEnumerable<ProductBrand>,IEnumerable<BrandDto>>(Brands);
            
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync( ProductQueryParams queryParams)
        {
            var Specifications = new ProductWithBrandandTypeSpecification(queryParams);
            var Products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(Specifications);
            return _mapper.Map<IEnumerable<Product>,IEnumerable<ProductDto>> (Products);
        }

        public Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {

            var Types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(false);
            return _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(Types);

        }

        public async Task<ProductDto?> GetProductByIdAsync(int Id)
        {
            var Specifications = new ProductWithBrandandTypeSpecification(Id);
            var Product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Specifications);
            return _mapper.Map<Product, ProductDto>(Product);

        }
    }
}
