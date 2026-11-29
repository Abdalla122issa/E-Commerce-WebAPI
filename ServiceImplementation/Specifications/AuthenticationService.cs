using AutoMapper;
using Domain.Exceptions;
using Domain.Module.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction.Services;
using Shared.Dto.AuthenticationDto;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    public class AuthenticationService(UserManager<ApplicationUser> userManager,IConfiguration configuration,IMapper mapper) : IAuthenticationService
    {
        public async Task<UserDto> LoginAsync(LoginDto loginDto)
        {
            //check if user exist
            var user=await userManager.FindByEmailAsync(loginDto.Email);
            if(user is null) 
                throw new UserNotFoundExcepetion(loginDto.Email);
            //if user exist go to check password
            var IsPassword = await userManager.CheckPasswordAsync(user, loginDto.Password);
            if (IsPassword)
            {
                //return UserDto
                return new UserDto()
                {
                    Email = user.Email,
                    Token =await CreateTokenAsync(user),
                    DisplayName = user.DisplayName,
                };
            }
            else
                throw new UnauthorizeExcepetion();
        }
        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            //claims
            var Claims=new List<Claim>()
            {
                new Claim(ClaimTypes.Email,user.Email),
                new(ClaimTypes.Name,user.UserName),
                new (ClaimTypes.NameIdentifier,user.Id)
            };
            //roles
            var Roles =await userManager.GetRolesAsync(user);
            foreach(var item in Roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, item));
            }
            //secretkey signature
            var secretkey = configuration["JWTOptions:SecretKey"];
            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretkey));
            var credentials=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var Token = new JwtSecurityToken(
                issuer: configuration["JWTOptions:Issuer"],
                audience: configuration["JWTOptions:Audience"],
                claims: Claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials

                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            // i need to register  to put data in applicationuser so i need to make mapping
            var newuser = new ApplicationUser()
            {
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber,
                UserName = registerDto.UserName
            };
            //creat new user
            var result = await userManager.CreateAsync(newuser, registerDto.Password);
            if (result.Succeeded)
            {
                return new UserDto()
                {
                    Email = newuser.Email,
                    DisplayName =await CreateTokenAsync(newuser),
                    Token = newuser.DisplayName,
                };
            }
            else
            {
                var errors=result.Errors.Select(e=>e.Description).ToList();
                throw new BadRequestExcepetion(errors);
            }
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var user =await userManager.FindByEmailAsync(email);
            return user is not null ;
        }

        public async Task<AddressDto> GetCurrentUserAddressAsync(string email)
        {
            var user = userManager.Users.Include(p => p.Address).FirstOrDefault(p => p.Email == email) ?? throw new UserNotFoundExcepetion(email);
            if (user is not null)
                return mapper.Map<Address, AddressDto>(user.Address);
            else
                throw new AddressNotFoundExcepetion(user.UserName);
        }

        public async Task<AddressDto> UpdateCurrentUserAddressAsync(string email, AddressDto addressDto)
        {
            var user=await userManager.Users.Include(p=>p.Address).FirstOrDefaultAsync(p => p.Email == email)?? throw new UserNotFoundExcepetion(email);
            if(user.Address is not null) //update
            {
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
                user.Address.Street = addressDto.Street;
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
            }
            else //user if found but not have address 
            {
                user.Address=mapper.Map<AddressDto,Address>(addressDto);
            }
            await userManager.UpdateAsync(user);
            return mapper.Map<Address, AddressDto>(user.Address);
        }

        public async Task<UserDto> GetCurrentUserAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if(user is not null) 
                return new UserDto() { DisplayName=user.DisplayName,Email=user.Email,Token=await CreateTokenAsync(user)};
            else 
                 throw new UserNotFoundExcepetion(email);
        }
    }
}
