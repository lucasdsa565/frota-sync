using FrotaSync.Data;
using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Services
{
    public class CsvImportador
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CsvImportador(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task ImportarAsync()
        {
            // Verifica se o banco já possui dados
            bool bancoPossuiDados =
                await _context.Veiculos.AnyAsync() ||
                await _context.Motoristas.AnyAsync() ||
                await _context.Alocacoes.AnyAsync() ||
                await _context.Manutencoes.AnyAsync();

            if (bancoPossuiDados)
            {
                Console.WriteLine("O banco já possui dados. Importação ignorada.");
                return;
            }

            string pasta = Path.Combine(
                _environment.ContentRootPath, "Data");

            // Lê os arquivos e ignora a primeira linha (cabeçalho)
            var veiculos = (await LerCsv(pasta, "veiculos.csv"))
                .Select(Veiculo.FromCsv).ToList();

            var motoristas = (await LerCsv(pasta, "motoristas.csv"))
                .Select(Motorista.FromCsv).ToList();

            var alocacoes = (await LerCsv(pasta, "alocacoes.csv"))
                .Select(Alocacao.FromCsv).ToList();

            var manutencoes = (await LerCsv(pasta, "manutencoes.csv"))
                .Select(Manutencao.FromCsv).ToList();

            // Adiciona os registros ao banco
            _context.Veiculos.AddRange(veiculos);
            _context.Motoristas.AddRange(motoristas);
            _context.Alocacoes.AddRange(alocacoes);
            _context.Manutencoes.AddRange(manutencoes);

            await _context.SaveChangesAsync();

            Console.WriteLine("Importação concluída!");
            Console.WriteLine($"Veículos: {veiculos.Count}");
            Console.WriteLine($"Motoristas: {motoristas.Count}");
            Console.WriteLine($"Alocações: {alocacoes.Count}");
            Console.WriteLine($"Manutenções: {manutencoes.Count}");
        }

        private async Task<string[]> LerCsv(
            string pasta, string arquivo)
        {
            string caminho = Path.Combine(pasta, arquivo);

            if (!File.Exists(caminho))
                throw new FileNotFoundException(
                    $"Arquivo CSV não encontrado: {caminho}");

            var linhas = await File.ReadAllLinesAsync(caminho);

            return linhas
                .Skip(1)
                .Where(linha => !string.IsNullOrWhiteSpace(linha))
                .ToArray();
        }
    }
}
