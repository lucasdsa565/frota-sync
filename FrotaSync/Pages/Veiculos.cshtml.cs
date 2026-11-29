using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;

namespace FrotaSync.Pages
{
    [Authorize]
    public class VeiculosModel : PageModel
    {
        private readonly FrotaService _service;

        public VeiculosModel(FrotaService service)
        {
            _service = service;
        }

        [BindProperty]
        public Veiculo NovoVeiculo { get; set; } = new();

        public List<Veiculo> Veiculos { get; set; } = new();

        public async Task OnGetAsync()
        {
            Veiculos = await _service.ListarVeiculos();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.SalvarVeiculo(NovoVeiculo);

            return RedirectToPage();
        }
    }
}