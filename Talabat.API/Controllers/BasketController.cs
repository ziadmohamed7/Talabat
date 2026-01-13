using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Repository.Contract;
using Talabat.Dtos;
using Talabat.Errors;

namespace Talabat.Controllers;

public class BasketController :BaseApiController
{
    private readonly IBasketRepository _basketRepository;
    private readonly IMapper _mapper;

    public BasketController(
        IBasketRepository basketRepository,
        IMapper mapper
        )
    {
        _basketRepository = basketRepository;
        _mapper = mapper;
    }

    [HttpGet] // Get : /api/basket?id=
    public async Task<ActionResult<CustomerBasket>> GetBasket(string id)
    {
        var basket  = await _basketRepository.GetBasketAsync(id);
        
        // if its null this meant its expired , so I will make new basket else return basket .
        return Ok(basket?? new CustomerBasket(id));
    }

    [HttpPost] // Post: /api/basket
    public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasketDto customerBasket)
    {
        // I need to make mapping 
        var mappedBasket = _mapper.Map<CustomerBasketDto, CustomerBasket>(customerBasket);
        var createdOrUpdatedBasket = await _basketRepository.UpdateBasketAsync(mappedBasket);

        if (createdOrUpdatedBasket is null)
          return BadRequest(new ApiResponseError(400));
        
        return Ok(createdOrUpdatedBasket);
    }

    [HttpDelete] // Delete : /api/basket?id=
    public async Task DeleteBasket(string id)
    {
         await _basketRepository.DeleteBasket(id);
    }


}