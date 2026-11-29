using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;

namespace FrotaSync.Pages
{
    [Authorize]
    public class ManutencoesModel : PageModel
    {
        private readonly FrotaService _service;

        public ManutencoesModel(FrotaService service)
        {
            _service = service;
        }

        [BindProperty]
        public Manutencao NovaManutencao { get; set; } = new();

        public List<Veiculo> Veiculos { get; set; } = new();
        public List<Manutencao> Manutencoes { get; set; } = new();

        public async Task OnGetAsync()
        {
            Veiculos = await _service.ListarVeiculos();
            Manutencoes = await _service.ListarManutencoes();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.RegistrarManutencao(NovaManutencao);

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostConcluirAsync(
            Guid manutencaoId)
        {
            await _service.ConcluirManutencao(manutencaoId);

            return RedirectToPage();
        }
    }
}
