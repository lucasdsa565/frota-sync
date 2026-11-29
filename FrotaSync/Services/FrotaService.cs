using FrotaSync.Data;
using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Services
{
    public class FrotaService
    {
        private readonly ApplicationDbContext _context;

        public FrotaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // VEÍCULOS
        // =========================

        public async Task<List<Veiculo>> ListarVeiculos()
        {
            return await _context.Veiculos.ToListAsync();
        }

        public async Task SalvarVeiculo(Veiculo veiculo)
        {
            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();
        }

        // =========================
        // MOTORISTAS
        // =========================

        public async Task<List<Motorista>> ListarMotoristas()
        {
            return await _context.Motoristas.ToListAsync();
        }

        public async Task SalvarMotorista(Motorista motorista)
        {
            _context.Motoristas.Add(motorista);
            await _context.SaveChangesAsync();
        }

        // =========================
        // ALOCAÇÕES
        // =========================

        public async Task<List<Alocacao>> ListarAlocacoes()
        {
            return await _context.Alocacoes.ToListAsync();
        }

        public async Task<(bool Sucesso, string Mensagem)>
            RegistrarAlocacao(Guid veiculoId, Guid motoristaId)
        {
            var veiculo = await _context.Veiculos
                .FirstOrDefaultAsync(v => v.Id == veiculoId);

            var motorista = await _context.Motoristas
                .FirstOrDefaultAsync(m => m.Id == motoristaId);

            if (veiculo == null || motorista == null)
                return (false, "Veículo ou motorista não encontrado.");

            if (!veiculo.EstaDisponivel())
                return (false, $"Operação não permitida. O veículo {veiculo.Placa} encontra-se indisponível ({veiculo.Status}).");

            if (!motorista.ValidarValidadeCnh())
                return (false, $"Alerta de CNH Vencida: {motorista.Nome} está com a CNH fora da validade.");

            if (!motorista.VerificarCompatibilidadeCategoria(veiculo.CategoriaExigida))
                return (false, $"Erro: A categoria da CNH do motorista {motorista.Nome} ({motorista.CategoriaCnh}) é incompatível. Exigida: {veiculo.CategoriaExigida}.");

            var alocacao = new Alocacao
            {
                VeiculoId = veiculoId,
                MotoristaId = motoristaId
            };

            veiculo.AlterarStatus("EM_USO");

            _context.Alocacoes.Add(alocacao);

            await _context.SaveChangesAsync();

            return (true, "Alocação realizada com sucesso! Status do veículo atualizado para EM_USO.");
        }

        public async Task<(bool Sucesso, string Mensagem)>
            EncerrarAlocacao(Guid alocacaoId, int novaQuilometragem)
        {
            var alocacao = await _context.Alocacoes
                .FirstOrDefaultAsync(a => a.Id == alocacaoId);

            if (alocacao == null || alocacao.StatusAlocacao != "ATIVA")
                return (false, "Alocação não encontrada ou já encerrada.");

            var veiculo = await _context.Veiculos
                .FirstOrDefaultAsync(v => v.Id == alocacao.VeiculoId);

            if (veiculo == null)
                return (false, "Veículo não encontrado.");

            if (novaQuilometragem < veiculo.Quilometragem)
                return (false, $"A nova quilometragem ({novaQuilometragem} km) não pode ser menor que a atual ({veiculo.Quilometragem} km).");

            veiculo.AtualizarQuilometragem(novaQuilometragem);
            veiculo.AlterarStatus("DISPONIVEL");

            alocacao.EncerrarAlocacao();

            await _context.SaveChangesAsync();

            return (true, "Alocação encerrada, quilometragem atualizada e veículo devolvido à frota.");
        }

        // =========================
        // MANUTENÇÕES
        // =========================

        public async Task<List<Manutencao>> ListarManutencoes()
        {
            return await _context.Manutencoes.ToListAsync();
        }

        public async Task RegistrarManutencao(Manutencao manutencao)
        {
            var veiculo = await _context.Veiculos
                .FirstOrDefaultAsync(v => v.Id == manutencao.VeiculoId);

            if (veiculo == null)
                throw new InvalidOperationException("Veículo não encontrado.");

            veiculo.AlterarStatus("EM_MANUTENCAO");

            _context.Manutencoes.Add(manutencao);

            await _context.SaveChangesAsync();
        }

        public async Task ConcluirManutencao(Guid manutencaoId)
        {
            var manutencao = await _context.Manutencoes
                .FirstOrDefaultAsync(m => m.Id == manutencaoId);

            if (manutencao == null || manutencao.StatusManutencao == "CONCLUIDA")
                return;

            var veiculo = await _context.Veiculos
                .FirstOrDefaultAsync(v => v.Id == manutencao.VeiculoId);

            manutencao.ConcluirManutencao();

            if (veiculo != null)
                veiculo.AlterarStatus("DISPONIVEL");

            await _context.SaveChangesAsync();
        }
    }
}
