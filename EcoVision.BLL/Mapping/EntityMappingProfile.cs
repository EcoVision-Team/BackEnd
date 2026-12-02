using AutoMapper;
using EcoVision.BLL.DTOs;
using EcoVision.Models.Entities;
namespace EcoVision.BLL.Mapping;
public sealed class EntityMappingProfile:Profile { public EntityMappingProfile(){ CreateMap<User,UserDto>().ForCtorParam(nameof(UserDto.Role),o=>o.MapFrom(s=>s.Role.ToString())).ForCtorParam(nameof(UserDto.EmailVerified),o=>o.MapFrom(s=>s.EmailVerifiedAt!=null)); } }
