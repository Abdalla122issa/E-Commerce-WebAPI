using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction.Services;
using Shared.Dto.AuthenticationDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class AuthenticationController(IServicesManager servicesManager):ControllerBase
    {
        //login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user=await servicesManager.AuthenticationService.LoginAsync(loginDto);
            return Ok(user);
        }
        //register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var user=await servicesManager.AuthenticationService.RegisterAsync(registerDto);
            return Ok(user);
        }
        //check email
        [HttpGet("CheckEmail")]
        public async Task<ActionResult<bool>>CheckEmail()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result= await servicesManager.AuthenticationService.CheckEmailAsync(email);
            return Ok(result);
        }
        //get current user
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            var result =await servicesManager.AuthenticationService.GetCurrentUserAsync(email);
            return Ok(result);
        }
        //get current user address
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var email=User.FindFirstValue(ClaimTypes.Email);
            var result=await servicesManager.AuthenticationService.GetCurrentUserAddressAsync(email);
            return Ok(result);
        }
        //update current user address
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(AddressDto addressDto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result =await servicesManager.AuthenticationService.UpdateCurrentUserAddressAsync(email, addressDto);
            return Ok(result);
        }

    }
}

