using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication;
using System.Text.Encodings.Web;
using FixIt.API.Models;

namespace FixIt.API.Services;

public class AuthService
{
    // Clé secrète HMAC-SHA256 pour signer et vérifier les tokens JWT
    private readonly byte[] _secretKey;

    public AuthService(IConfiguration configuration)
{
    var secret = configuration["Jwt:Key"];

    if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
    {
        throw new InvalidOperationException(
            "Jwt__Key est absente ou trop courte (32 caractères minimum).");
    }

    _secretKey = Encoding.UTF8.GetBytes(secret);
}

    // 1. HACHAGE DU MOT DE PASSE (PBKDF2 + SHA256 + Sel aléatoire de 16 octets)
    public string HacherMotDePasse(string motDePasse)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(motDePasse),
            salt,
            iterations: 100_000,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: 32
        );

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    // 2. VÉRIFICATION DU MOT DE PASSE
    public bool VerifierMotDePasse(string motDePasseSaisi, string motDePasseHashStocke)
    {
        var parties = motDePasseHashStocke.Split('.');
        if (parties.Length != 2) return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parties[0]);
            byte[] hashAttendu = Convert.FromBase64String(parties[1]);

            byte[] hashCalcule = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(motDePasseSaisi),
                salt,
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32
            );

            return CryptographicOperations.FixedTimeEquals(hashCalcule, hashAttendu);
        }
        catch
        {
            return false;
        }
    }

    // 3. GÉNÉRATION D'UN JETON JWT STANDARD (HS256)
    public (string Token, DateTime Expiration) GenererTokenJwt(Utilisateur utilisateur)
    {
        var expiration = DateTime.UtcNow.AddHours(12);
        var expUnix = new DateTimeOffset(expiration).ToUnixTimeSeconds();
        var iatUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var headerJson = JsonSerializer.Serialize(new { alg = "HS256", typ = "JWT" });
        var payloadJson = JsonSerializer.Serialize(new
        {
            sub = utilisateur.Id.ToString(),
            email = utilisateur.Email,
            name = utilisateur.NomComplet,
            role = utilisateur.Role,
            iat = iatUnix,
            exp = expUnix
        });

        string headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        string payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
        string contenuASigner = $"{headerBase64}.{payloadBase64}";

        using var hmac = new HMACSHA256(_secretKey);
        byte[] signatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(contenuASigner));
        string signatureBase64 = Base64UrlEncode(signatureBytes);

        return ($"{contenuASigner}.{signatureBase64}", expiration);
    }

    // 4. VALIDATION ET EXTRACTION DES CLAIMS DU JETON JWT
    public ClaimsPrincipal? ValiderTokenJwt(string token)
    {
        var parties = token.Split('.');
        if (parties.Length != 3) return null;

        string contenuSigne = $"{parties[0]}.{parties[1]}";
        using var hmac = new HMACSHA256(_secretKey);
        byte[] signatureCalculee = hmac.ComputeHash(Encoding.UTF8.GetBytes(contenuSigne));
        string signatureAttendueBase64 = Base64UrlEncode(signatureCalculee);

        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(parties[2]),
                Encoding.UTF8.GetBytes(signatureAttendueBase64)))
        {
            return null;
        }

        try
        {
            string payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(parties[1]));
            using var doc = JsonDocument.Parse(payloadJson);
            var root = doc.RootElement;

            if (root.TryGetProperty("exp", out var expProp))
            {
                long expUnix = expProp.GetInt64();
                if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expUnix)
                {
                    return null; // Token expiré
                }
            }

            string userId = root.GetProperty("sub").GetString() ?? "";
            string email = root.GetProperty("email").GetString() ?? "";
            string nom = root.GetProperty("name").GetString() ?? "";
            string role = root.GetProperty("role").GetString() ?? "User";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, nom),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, "FixItJwt");
            return new ClaimsPrincipal(identity);
        }
        catch
        {
            return null;
        }
    }

    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static byte[] Base64UrlDecode(string input)
    {
        string base64 = input.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}

// Handler d'authentification ASP.NET Core qui lit l'en-tête "Authorization: Bearer <token>"
public class FixItJwtAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly AuthService _authService;

    public FixItJwtAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        AuthService authService)
        : base(options, logger, encoder)
    {
        _authService = authService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authHeaderValues))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        string authHeader = authHeaderValues.ToString();
        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        string token = authHeader["Bearer ".Length..].Trim();
        if (string.IsNullOrEmpty(token))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var principal = _authService.ValiderTokenJwt(token);
        if (principal == null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Jeton JWT invalide ou expiré."));
        }

        var ticket = new AuthenticationTicket(principal, Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
