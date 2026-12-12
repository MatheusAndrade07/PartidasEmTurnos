namespace Partidas.Api.Dominio;

public sealed class Sala
{
    public const int LimiteApelido = 30;
    public const string TabuleiroInicial = ".........";

    private static readonly int[][] LinhasVencedoras =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];

    public Guid Id { get; private set; }
    public string Anfitriao { get; private set; }
    public string? Convidado { get; private set; }
    public string Tabuleiro { get; private set; } = TabuleiroInicial;

    public char? Vencedor
    {
        get
        {
            foreach (var linha in LinhasVencedoras)
            {
                var simbolo = Tabuleiro[linha[0]];
                if (simbolo != '.' && simbolo == Tabuleiro[linha[1]] && simbolo == Tabuleiro[linha[2]])
                    return simbolo;
            }

            return null;
        }
    }

    public bool Empate => !Tabuleiro.Contains('.') && Vencedor is null;

    public char? ProximoSimbolo
    {
        get
        {
            var livres = Tabuleiro.Count(casa => casa == '.');
            if (Convidado is null || livres == 0 || Vencedor.HasValue)
                return null;

            return livres % 2 == 1 ? 'X' : 'O';
        }
    }

    private Sala(string anfitriao)
    {
        Anfitriao = anfitriao;
    }

    public static Sala Criar(string anfitriao) =>
        new(NormalizarApelido(anfitriao)) { Id = Guid.NewGuid() };

    public void ReceberConvidado(string apelido)
    {
        var convidado = NormalizarApelido(apelido);

        if (Convidado is not null)
            throw new InvalidOperationException("A sala já tem dois jogadores.");

        if (string.Equals(Anfitriao, convidado, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("O apelido já está em uso nesta sala.");

        Convidado = convidado;
    }

    public void Jogar(char simbolo, int casa)
    {
        if (casa is < 1 or > 9)
            throw new ArgumentOutOfRangeException(nameof(casa), "Escolha uma casa entre 1 e 9.");

        if (Convidado is null)
            throw new InvalidOperationException("Aguarde o segundo jogador.");

        var proximo = ProximoSimbolo ?? throw new InvalidOperationException("A partida já terminou.");
        if (simbolo != proximo)
            throw new InvalidOperationException("Aguarde sua vez.");

        var indice = casa - 1;
        if (Tabuleiro[indice] != '.')
            throw new InvalidOperationException("A casa já está ocupada.");

        var casas = Tabuleiro.ToCharArray();
        casas[indice] = simbolo;
        Tabuleiro = new string(casas);
    }

    private static string NormalizarApelido(string apelido)
    {
        if (string.IsNullOrWhiteSpace(apelido) || apelido.Trim().Length > LimiteApelido)
            throw new ArgumentException($"Informe um apelido entre 1 e {LimiteApelido} caracteres.");

        return apelido.Trim();
    }
}
