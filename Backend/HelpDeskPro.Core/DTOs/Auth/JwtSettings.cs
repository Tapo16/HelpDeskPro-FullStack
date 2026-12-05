using System;
using System.Collections.Generic;
using System.Text;

namespace HelpDeskPro.Core.DTOs.Auth
{
    public class JwtSettings
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpiryMinutes { get; set; }
        public string SecretKey { get; set; } = string.Empty;
    }
}