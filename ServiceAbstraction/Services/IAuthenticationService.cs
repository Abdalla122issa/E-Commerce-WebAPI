using Shared.Dto.AuthenticationDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Services
{
    public interface IAuthenticationService
    {
        //login
        Task<UserDto> LoginAsync(LoginDto loginDto);
        // register
        Task<UserDto> RegisterAsync(RegisterDto registerDto);
        // check email take email and return bool
        Task<bool> CheckEmailAsync(string email);
        //get current user address take email and return address of current user
        Task<AddressDto> GetCurrentUserAddressAsync(string email);
        //update current user address take email and address and return new address after update
        Task<AddressDto> UpdateCurrentUserAddressAsync(string email, AddressDto addressDto);
        //get current user take email and return token dispalyname, email
        Task<UserDto>GetCurrentUserAsync(string email);
    }
}
