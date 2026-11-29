using AutoMapper;
using Domain.Module.IdentityModule;
using Shared.Dto.AuthenticationDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.MappingProfile
{
    public class IdentityProfile:Profile
    {
        public IdentityProfile()
                {
                    CreateMap<Address,AddressDto>().ReverseMap();
                }
    }
}
