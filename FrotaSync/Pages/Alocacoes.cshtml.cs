using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;

namespace FrotaSync.Pages
{
    [Authorize]
    public class AlocacoesModel : PageModel
    {
        private readonly FrotaService _service;

        public AlocacoesModel(FrotaService service)
        {
            _service = service;
        }

        [BindProperty]
        public Guid VeiculoId { get; set; }

        [BindProperty]
        public Guid MotoristaId { get; set; }

        public List<Veiculo> Veiculos { get; set; } = new();
        public List<Motorista> Motoristas { get; set; } = new();
        public List<Alocacao> Alocacoes { get; set; } = new();

        public string? MensagemErro { get; set; }
        public string? MensagemSucesso { get; set; }

        public async Task OnGetAsync()
        {
            await CarregarDadosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var resultado = await _service.RegistrarAlocacao(
                VeiculoId, MotoristaId);

            if (!resultado.Sucesso)
                MensagemErro = resultado.Mensagem;
            else
                MensagemSucesso = resultado.Mensagem;

            await CarregarDadosAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostEncerrarAsync(
            Guid alocacaoId, int novaKm)
        {
            var resultado = await _service.EncerrarAlocacao(
                alocacaoId, novaKm);

            if (!resultado.Sucesso)
                MensagemErro = resultado.Mensagem;
            else
                MensagemSucesso = resultado.Mensagem;

            await CarregarDadosAsync();

            return Page();
        }

        private async Task CarregarDadosAsync()
        {
            Veiculos = await _service.ListarVeiculos();
            Motoristas = await _service.ListarMotoristas();
            Alocacoes = await _service.ListarAlocacoes();
        }
    }
}
