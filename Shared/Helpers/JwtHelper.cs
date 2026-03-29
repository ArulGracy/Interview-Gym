using System.IdentityModel.Tokens.Jwt;

namespace ProIdentity.Shared.Helpers
{
    public static class JwtHelper
    {
        public static string GetEmail(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims.First(x => x.Type.Contains("email")).Value;
        }
    }
}
