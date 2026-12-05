using HelpDeskPro.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}