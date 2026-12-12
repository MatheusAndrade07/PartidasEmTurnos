using Microsoft.EntityFrameworkCore;
using Partidas.Api.Dominio;

namespace Partidas.Api.Persistencia;

public sealed class PartidasContexto(DbContextOptions<PartidasContexto> options) : DbContext(options)
{
    public DbSet<Sala> Salas => Set<Sala>();

    public DbSet<AcessoJogador> Acessos => Set<AcessoJogador>();

    public async Task<char?> ObterSimboloDoJogador(Guid salaId, string? chave, CancellationToken cancelamento)
    {
        var resumo = AcessoJogador.CalcularResumo(chave);
        if (resumo is null)
            return null;

        return await Acessos
            .Where(a => a.SalaId == salaId && a.ResumoChave == resumo)
            .Select(a => (char?)a.Simbolo)
            .SingleOrDefaultAsync(cancelamento);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var acesso = modelBuilder.Entity<AcessoJogador>();
        acesso.HasKey(a => new { a.SalaId, a.Simbolo });
        acesso.Property(a => a.ResumoChave).HasColumnType("binary(32)");
        acesso.HasOne<Sala>().WithMany().HasForeignKey(a => a.SalaId);

        var sala = modelBuilder.Entity<Sala>();
        sala.Property(s => s.Anfitriao).HasMaxLength(Sala.LimiteApelido);
        sala.Property(s => s.Convidado).HasMaxLength(Sala.LimiteApelido);
        sala.Property(s => s.Tabuleiro).HasMaxLength(9).IsUnicode(false).HasDefaultValue(Sala.TabuleiroInicial);
        sala.Property<byte[]>("Versao").IsRowVersion();
    }
}
