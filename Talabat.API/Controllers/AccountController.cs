using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Entities.OrderAggregate;
using Talabat.Core.Services.Contract;
using Talabat.Dtos;
using Talabat.Errors;
using Talabat.Extentions;

namespace Talabat.Controllers;

public class AccountController : BaseApiController
{
    private readonly UserManager<AppUSer> _userManager;
    private readonly SignInManager<AppUSer> _signInManager;
    private readonly ITokenService _tokenService;

    public AccountController(UserManager<AppUSer> userManager, SignInManager<AppUSer> signInManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }


    [HttpPost("login")]   // Post : /api/account/login
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);

        if (user is null)
            return Unauthorized(new ApiResponseError(401));

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

        if (result.Succeeded is false)
            return Unauthorized(new ApiResponseError(401));

        return Ok(new UserDto()
        {
            DisplayName = user.DisplayName,
            Email = user.Email,
            Token = await _tokenService.CreateTokenAsync(user)
        });
    }

    [HttpPost("register")]   // Post : /api/account/register
    public async Task<ActionResult<UserDto>> Register(RegisterDto model)
    {
        if (CheckEmailExists(model.Email).Result.Value)
        {
            return BadRequest(new ApiValidationErrorResponse() { Errors = new []{"this email is already in use"}});
        }

        var user = new AppUSer()
        {
            DisplayName = model.DisplayName,
            UserName = model.Email.Split("@")[0],
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            Address = new Address(model.FirstName, model.LastName, model.Street, model.City, model.Country)
        };
        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded is false)
            return BadRequest(new ApiResponseError(400));

        return Ok(new UserDto()
        {
            DisplayName = user.DisplayName,
            Email = user.Email,
            Token = await _tokenService.CreateTokenAsync(user)
        });
    }

    [HttpGet("emailexists")]
    public async Task<ActionResult<bool>> CheckEmailExists(string email)
    {
        return await _userManager.FindByEmailAsync(email) != null;
    }

    [Authorize]
    [HttpGet("address")]
    public async Task<ActionResult<AddressDto>> GetUserAddress()
    {
        var user = await _userManager.FindUserWithAddressAsync(User);

        var address = new AddressDto()
        {
            FirstName = user.Address.FirstName,
            LastName = user.Address.LastName,
            City = user.Address.City,
            Country = user.Address.Country,
            Street = user.Address.Street
        };

        return Ok(address);
    }

    [Authorize]
    [HttpPut("address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress(AddressDto address)
    {
        var user = await _userManager.FindUserWithAddressAsync(User);

        user.Address.FirstName = address.FirstName;
        user.Address.LastName = address.LastName;
        user.Address.City = address.City;
        user.Address.Country = address.Country;
        user.Address.Street = address.Street;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded) return Ok(address);

        return BadRequest("Problem updating the user");
    }
}