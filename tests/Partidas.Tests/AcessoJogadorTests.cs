using Partidas.Api.Dominio;

namespace Partidas.Tests;

public class AcessoJogadorTests
{
    [Fact]
    public void EmiteChavesIndependentesParaOsParticipantes()
    {
        var sala = Guid.NewGuid();
        var anfitriao = AcessoJogador.Emitir(sala, 'X', out var chaveX);
        var convidado = AcessoJogador.Emitir(sala, 'O', out var chaveO);

        Assert.NotEqual(chaveX, chaveO);
        Assert.Equal(anfitriao.ResumoChave, AcessoJogador.CalcularResumo(chaveX));
        Assert.Equal(convidado.ResumoChave, AcessoJogador.CalcularResumo(chaveO));
        Assert.NotEqual(Convert.FromHexString(chaveX), anfitriao.ResumoChave);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("curta")]
    public void IgnoraChaveComTamanhoInvalido(string? chave)
    {
        Assert.Null(AcessoJogador.CalcularResumo(chave));
    }

    [Fact]
    public void IgnoraChaveComCaracteresInvalidos()
    {
        Assert.Null(AcessoJogador.CalcularResumo(new string('z', 64)));
    }
}
