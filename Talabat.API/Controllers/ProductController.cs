using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Talabat.Core.Entities;
using Talabat.Core.Repository.Contract;
using Talabat.Core.Specifications;
using Talabat.Core.Specifications.ProductSpecs;
using Talabat.Dtos;
using Talabat.Dtos.Profiles;
using Talabat.Errors;

namespace Talabat.Controllers;

public class ProductController:BaseApiController
{
    private readonly IGenericRepository<Product> _productRepo;
    private readonly IGenericRepository<ProductBrand> _brandRepo;
    private readonly IGenericRepository<ProductCategory> _categoryRepo;
    private readonly IMapper _mapper;

    public ProductController(IGenericRepository<Product> productRepo ,
        IGenericRepository<ProductBrand> brandRepo,
        IGenericRepository<ProductCategory> categoryRepo
        , IMapper mapper)
    {
        _productRepo = productRepo;
        _brandRepo = brandRepo;
        _categoryRepo = categoryRepo;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetAllProducts( [FromQuery] ProductSpecificationParams specParams)
    {
        var spec = new ProductWithCategoryAndBrandSpecifications(specParams);
        var products = await _productRepo.GetAllWithSpecAsync(spec);

        var data = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(products);

        var countSpec = new ProductsForFiltrationWithCountSpecification(specParams);

        var count = await _productRepo.GetCountAsync(countSpec);
        
        return Ok(new Pagination<ProductToReturnDto>(specParams.PageIndex , specParams.PageSize,count,data));
    } 
    
    [ProducesResponseType(typeof(ProductToReturnDto) , StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseError) , StatusCodes.Status404NotFound)]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
    {
        var spec = new ProductWithCategoryAndBrandSpecifications(id);
        var product = await _productRepo.GetWithSpecAsync(spec);

        if (product is null)
        {
            return NotFound(new ApiResponseError(404));
        }
        return Ok(_mapper.Map<Product,ProductToReturnDto>(product));
    }
    
    [HttpGet("brands")]
    public async Task<ActionResult <IReadOnlyList<ProductBrand>>> GetAllBrands()
    {
        return Ok(await _brandRepo.GetAllAsync());
    }
    
      
    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetAllCategories()
    {
        return Ok(await _categoryRepo.GetAllAsync());
    }
}