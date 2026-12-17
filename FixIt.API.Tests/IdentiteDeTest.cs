using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FixIt.API.Tests;

/// <summary>
/// Donne une identité (rôle et identifiant lus depuis les claims, comme avec un jeton JWT)
/// à n'importe quel contrôleur. userId null simule une requête sans jeton.
/// </summary>
public static class IdentiteDeTest
{
    public static T Avec<T>(this T controleur, int? userId, string role) where T : ControllerBase
    {
        var claims = new List<Claim> { new(ClaimTypes.Role, role) };
        if (userId.HasValue)
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
        }

        controleur.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"))
            }
        };
        return controleur;
    }
}
