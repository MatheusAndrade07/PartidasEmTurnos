using Partidas.Api.Dominio;

namespace Partidas.Tests;

public class JogadasTests
{
    [Fact]
    public void AguardaConvidadoParaLiberarPrimeiraJogada()
    {
        var sala = Sala.Criar("Torre");

        Assert.Null(sala.ProximoSimbolo);
        Assert.Throws<InvalidOperationException>(() => sala.Jogar('X', 1));
        sala.ReceberConvidado("Bispo");
        Assert.Equal('X', sala.ProximoSimbolo);
    }

    [Fact]
    public void JogadaRecusadaPreservaTurnoETabuleiro()
    {
        var sala = JogarSequencia("1");

        Assert.Throws<InvalidOperationException>(() => sala.Jogar('X', 2));
        Assert.Throws<InvalidOperationException>(() => sala.Jogar('O', 1));
        Assert.Equal("X........", sala.Tabuleiro);
        Assert.Equal('O', sala.ProximoSimbolo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void RejeitaCasaForaDoTabuleiro(int casa)
    {
        var sala = JogarSequencia("");
        Assert.Throws<ArgumentOutOfRangeException>(() => sala.Jogar('X', casa));
        Assert.Equal(Sala.TabuleiroInicial, sala.Tabuleiro);
    }

    [Theory]
    [InlineData("14253")]
    [InlineData("41526")]
    [InlineData("71829")]
    [InlineData("12437")]
    [InlineData("21538")]
    [InlineData("31629")]
    [InlineData("12539")]
    [InlineData("31527")]
    public void ReconheceCadaLinhaVencedora(string casas)
    {
        var sala = JogarSequencia(casas);

        Assert.Equal('X', sala.Vencedor);
        Assert.False(sala.Empate);
        Assert.Null(sala.ProximoSimbolo);
        Assert.Throws<InvalidOperationException>(() => sala.Jogar('O', 4));
    }

    [Fact]
    public void ConvidadoTambemPodeVencer()
    {
        var sala = JogarSequencia("142576");
        Assert.Equal('O', sala.Vencedor);
    }

    [Fact]
    public void NonaJogadaPodeDecidirUmaVitoria()
    {
        var sala = JogarSequencia("123456879");
        Assert.Equal('X', sala.Vencedor);
        Assert.False(sala.Empate);
    }

    [Fact]
    public void TabuleiroCheioSemLinhaVencedoraEncerraEmEmpate()
    {
        var sala = JogarSequencia("123546879");
        Assert.True(sala.Empate);
        Assert.Null(sala.Vencedor);
        Assert.Null(sala.ProximoSimbolo);
        Assert.Throws<InvalidOperationException>(() => sala.Jogar('O', 1));
    }

    private static Sala JogarSequencia(string casas)
    {
        var sala = Sala.Criar("Torre");
        sala.ReceberConvidado("Bispo");
        for (var indice = 0; indice < casas.Length; indice++)
        {
            var simbolo = indice % 2 == 0 ? 'X' : 'O';
            sala.Jogar(simbolo, casas[indice] - '0');
        }

        return sala;
    }
}
