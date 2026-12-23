using FixIt.API.DTOs;
using FixIt.API.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace FixIt.API.Tests;

public class PolitiqueMotDePasseTests
{
    [Theory]
    [InlineData("123456")]    // ancien minimum accepté
    [InlineData("abc123")]    // trop court
    [InlineData("password")]  // pas de chiffre
    [InlineData("12345678")]  // pas de lettre
    [InlineData("Password1")] // mot de passe très courant
    [InlineData("azerty123")] // mot de passe très courant
    public void Mot_de_passe_faible_est_refuse(string motDePasse)
    {
        Assert.False(MotDePasseFortAttribute.EstValide(motDePasse, out var erreur));
        Assert.False(string.IsNullOrEmpty(erreur));
    }

    [Theory]
    [InlineData("Soleil2026x")]
    [InlineData("Tr0ub4dor-lune")]
    public void Mot_de_passe_solide_est_accepte(string motDePasse)
    {
        Assert.True(MotDePasseFortAttribute.EstValide(motDePasse, out var erreur));
        Assert.Null(erreur);
    }

    [Fact]
    public void AuthService_refuse_de_demarrer_sans_cle_jwt()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
        Assert.Throws<InvalidOperationException>(() => new AuthService(configuration));
    }
}