
using FrotaSync.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tabelas do sistema de gestão de frota
        public DbSet<Veiculo> Veiculos { get; set; }
        public DbSet<Motorista> Motoristas { get; set; }
        public DbSet<Alocacao> Alocacoes { get; set; }
        public DbSet<Manutencao> Manutencoes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Relacionamento entre Alocacao e Veiculo
            builder.Entity<Alocacao>()
                .HasOne<Veiculo>()
                .WithMany()
                .HasForeignKey(a => a.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento entre Alocacao e Motorista
            builder.Entity<Alocacao>()
                .HasOne<Motorista>()
                .WithMany()
                .HasForeignKey(a => a.MotoristaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento entre Manutencao e Veiculo
            builder.Entity<Manutencao>()
                .HasOne<Veiculo>()
                .WithMany()
                .HasForeignKey(m => m.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuração do valor estimado da manutenção
            builder.Entity<Manutencao>()
                .Property(m => m.ValorEstimado)
                .HasPrecision(18, 2);
        }
    }
}
