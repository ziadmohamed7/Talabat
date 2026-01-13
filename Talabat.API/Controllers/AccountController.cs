using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Dtos;
using Talabat.Errors;

namespace Talabat.Controllers;

public class AccountController : BaseApiController
{
    private readonly UserManager<AppUSer> _userManager;
    private readonly SignInManager<AppUSer> _signInManager;

    public AccountController(UserManager<AppUSer> userManager , SignInManager<AppUSer> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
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
            Token = "this will be generated soon"
        });
    }

    [HttpPost("register")]   // Post : /api/account/register
    public async Task<ActionResult<UserDto>> Register(RegisterDto model)
    {
        var user = new AppUSer()
        {
            DisplayName = model.DisplayName,
            UserName = model.Email.Split("@")[0],
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };
        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded is false)
            return BadRequest(new ApiResponseError(400));

        return Ok(new UserDto()
        {
            DisplayName = user.DisplayName,
            Email = user.Email,
            Token = "this will be generate sooon"
        });
    }
}