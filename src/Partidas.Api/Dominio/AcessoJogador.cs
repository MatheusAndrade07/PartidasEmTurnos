using System.Security.Cryptography;

namespace Partidas.Api.Dominio;

public sealed class AcessoJogador
{
    public Guid SalaId { get; private set; }
    public char Simbolo { get; private set; }
    public byte[] ResumoChave { get; private set; }

    private AcessoJogador(Guid salaId, char simbolo, byte[] resumoChave)
    {
        SalaId = salaId;
        Simbolo = simbolo;
        ResumoChave = resumoChave;
    }

    public static AcessoJogador Emitir(Guid salaId, char simbolo, out string chave)
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        chave = Convert.ToHexString(bytes);
        return new AcessoJogador(salaId, simbolo, SHA256.HashData(bytes));
    }

    public static byte[]? CalcularResumo(string? chave)
    {
        if (chave?.Length != 64)
            return null;

        Span<byte> bytes = stackalloc byte[32];
        return Convert.FromHexString(chave, bytes, out _, out _) == System.Buffers.OperationStatus.Done
            ? SHA256.HashData(bytes)
            : null;
    }
}
