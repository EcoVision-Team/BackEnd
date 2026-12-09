using EcoVision.BLL.DTOs.Common;

namespace EcoVision.BLL.Interfaces;

public interface IJwtTokenGenerator
{
    AccessTokenDto Generate(Guid userId, string name, string email, string role, string securityStamp);
}