using PrimeTechAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeTechAPI.Application.Abstraction;

public interface IJwtService
{
    string GenerateToken(User user);
    string GeneratePasswordResetToken(User user);  
    int? ValidatePasswordResetToken(string token);

}
