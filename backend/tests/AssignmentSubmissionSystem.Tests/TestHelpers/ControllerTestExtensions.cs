using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentSubmissionSystem.Tests.TestHelpers;

public static class ControllerTestExtensions
{
    /// <summary>
    /// Attaches a fake ClaimsPrincipal to the controller, mirroring the claims
    /// JwtTokenGenerator puts on a real token (short "sub"/"role" keys) — so
    /// BaseApiController's CurrentUserId / CurrentUserRole behave exactly as
    /// they would at runtime.
    /// </summary>
    public static void SetUser<T>(this T controller, int userId, string role) where T : ControllerBase
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim("role", role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }
}
