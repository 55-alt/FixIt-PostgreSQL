using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FixIt.API.Models;
using FixIt.API.Services;
using Microsoft.Extensions.Configuration;

namespace FixIt.API.Tests;

/// <summary>Tests de AuthService : hachage PBKDF2 et jeton JWT HS256 (sécurité, action I2).</summary>
public class AuthServiceTests
{
    private const string Cle = "cle-de-test-uniquement-0123456789-ABCDEFGHIJKLMNOP";

    private static AuthService Creer(string cle = Cle) =>
        new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = cle })
            .Build());

    private static Utilisateur UnUtilisateur(string role = "Technician") =>
        new() { Id = 7, Email = "t@test.local", NomComplet = "Tech Test", Role = role };

    private static string B64Url(byte[] b) =>
        Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    // Fabrique un jeton correctement signé avec un payload arbitraire (pour simuler expiration, etc.)
    private static string Signer(string cle, string payloadJson)
    {
        var entete = B64Url(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
        var payload = B64Url(Encoding.UTF8.GetBytes(payloadJson));
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(cle));
        var signature = B64Url(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{entete}.{payload}")));
        return $"{entete}.{payload}.{signature}";
    }

    [Fact]
    public void MotDePasse_BonneSaisie_EstVerifie_MauvaiseSaisie_EstRefusee()
    {
        var auth = Creer();
        var hash = auth.HacherMotDePasse("Secret123!");

        Assert.True(auth.VerifierMotDePasse("Secret123!", hash));
        Assert.False(auth.VerifierMotDePasse("secret123!", hash));
    }

    [Fact]
    public void MemeMotDePasse_DonneDeuxHashDifferents_GraceAuSel()
    {
        var auth = Creer();

        Assert.NotEqual(auth.HacherMotDePasse("Secret123!"), auth.HacherMotDePasse("Secret123!"));
    }

    [Theory]
    [InlineData("pas-un-hash")]
    [InlineData("a.b.c")]
    [InlineData("%%%.%%%")]
    public void HashStockeMalForme_RetourneFalseSansException(string hashStocke)
    {
        Assert.False(Creer().VerifierMotDePasse("Secret123!", hashStocke));
    }

    [Fact]
    public void JetonGenere_EstValide_EtPorteLesClaimsDeLUtilisateur()
    {
        var auth = Creer();
        var (token, expiration) = auth.GenererTokenJwt(UnUtilisateur("Technician"));

        var principal = auth.ValiderTokenJwt(token);

        Assert.NotNull(principal);
        Assert.Equal("7", principal!.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal("t@test.local", principal.FindFirstValue(ClaimTypes.Email));
        Assert.Equal("Tech Test", principal.FindFirstValue(ClaimTypes.Name));
        Assert.Equal("Technician", principal.FindFirstValue(ClaimTypes.Role));
        Assert.True(expiration > DateTime.UtcNow.AddHours(11));
    }

    [Theory]
    [InlineData("")]
    [InlineData("un.deux")]
    [InlineData("un.deux.trois.quatre")]
    public void JetonSansTroisParties_EstRejete(string token)
    {
        Assert.Null(Creer().ValiderTokenJwt(token));
    }

    [Fact]
    public void JetonSigneAvecUneAutreCle_EstRejete()
    {
        var (token, _) = Creer("une-autre-cle-secrete-0123456789-ABCDEFGHIJKLMNOP").GenererTokenJwt(UnUtilisateur());

        Assert.Null(Creer().ValiderTokenJwt(token));
    }

    [Fact]
    public void PayloadModifieSansResigner_EstRejete_PasDEscaladeDePrivileges()
    {
        var auth = Creer();
        var (token, _) = auth.GenererTokenJwt(UnUtilisateur("User"));
        var parties = token.Split('.');
        var payloadAdmin = B64Url(Encoding.UTF8.GetBytes(
            "{\"sub\":\"7\",\"email\":\"t@test.local\",\"name\":\"Tech Test\",\"role\":\"Admin\",\"exp\":9999999999}"));

        Assert.Null(auth.ValiderTokenJwt($"{parties[0]}.{payloadAdmin}.{parties[2]}"));
    }

    [Fact]
    public void JetonExpire_EstRejete_MemeAvecUneSignatureValide()
    {
        var expire = DateTimeOffset.UtcNow.AddMinutes(-5).ToUnixTimeSeconds();
        var token = Signer(Cle, $"{{\"sub\":\"7\",\"email\":\"t@test.local\",\"name\":\"T\",\"role\":\"User\",\"exp\":{expire}}}");

        Assert.Null(Creer().ValiderTokenJwt(token));
    }

    [Fact]
    public void JetonValideMaisPayloadIncomplet_EstRejete()
    {
        var token = Signer(Cle, "{\"sub\":\"7\"}");   // pas d'email, de nom ni de rôle

        Assert.Null(Creer().ValiderTokenJwt(token));
    }
}
