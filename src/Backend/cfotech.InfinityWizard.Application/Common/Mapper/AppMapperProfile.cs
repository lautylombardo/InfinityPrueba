using AutoMapper;
using cfotech.InfinityWizard.Infrastructure.Entities;
using pfr.poc.Common.DTOs;

namespace pfr.poc.Application.Common.Mapper
{
    public class AppMapperProfile : Profile
    {
        public AppMapperProfile()
        {
            CreateMap<TenantUserDto, TenantUser>()
                .ReverseMap();
        }        
    }
}
