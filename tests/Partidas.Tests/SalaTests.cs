using Partidas.Api.Dominio;

namespace Partidas.Tests;

public class SalaTests
{
    [Fact]
    public void NovaSalaAguardaConvidado()
    {
        var sala = Sala.Criar(" Torre ");

        Assert.NotEqual(Guid.Empty, sala.Id);
        Assert.Equal("Torre", sala.Anfitriao);
        Assert.Null(sala.Convidado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("1234567890123456789012345678901")]
    public void RejeitaApelidoInvalido(string apelido)
    {
        Assert.Throws<ArgumentException>(() => Sala.Criar(apelido));
    }

    [Fact]
    public void RejeitaApelidoDoAnfitriaoMesmoComOutraCapitalizacao()
    {
        var sala = Sala.Criar("Torre");

        Assert.Throws<InvalidOperationException>(() => sala.ReceberConvidado(" torre "));
        Assert.Null(sala.Convidado);
    }

    [Fact]
    public void PreservaPrimeiroConvidadoQuandoSalaEstaCheia()
    {
        var sala = Sala.Criar("Torre");
        sala.ReceberConvidado(" Bispo ");

        Assert.Throws<InvalidOperationException>(() => sala.ReceberConvidado("Peao"));
        Assert.Equal("Bispo", sala.Convidado);
    }
}
