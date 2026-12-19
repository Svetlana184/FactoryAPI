using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class AuthOptions
{
    public const string ISSUER = "AuthServer";
    public const string AUDIENCE = "Client";
    const string KEY = "super_secret_key!123";
    public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
        new(Encoding.UTF8.GetBytes(KEY));
}
