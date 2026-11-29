using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;

namespace FrotaSync.Pages
{
    [Authorize]
    public class MotoristasModel : PageModel
    {
        private readonly FrotaService _service;

        public MotoristasModel(FrotaService service)
        {
            _service = service;
        }

        [BindProperty]
        public Motorista NovoMotorista { get; set; } = new();

        public List<Motorista> Motoristas { get; set; } = new();

        public async Task OnGetAsync()
        {
            Motoristas = await _service.ListarMotoristas();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _service.SalvarMotorista(NovoMotorista);

            return RedirectToPage();
        }
    }
}
