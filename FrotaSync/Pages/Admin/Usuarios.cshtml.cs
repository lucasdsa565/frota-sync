using FrotaSync.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Pages.Admin
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsuariosModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public List<UsuarioItem> Usuarios { get; set; } = new();

        [BindProperty]
        public string UsuarioId { get; set; } = string.Empty;

        [BindProperty]
        public string Funcao { get; set; } = string.Empty;

        public string? Mensagem { get; set; }

        public async Task OnGetAsync()
        {
            await CarregarUsuariosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var usuario = await _userManager.FindByIdAsync(UsuarioId);

            if (usuario == null)
            {
                Mensagem = "Usuário não encontrado.";
                await CarregarUsuariosAsync();
                return Page();
            }

            // Impedir que o administrador altere a própria função
            var usuarioAtual = await _userManager.GetUserAsync(User);

            if (usuarioAtual?.Id == usuario.Id)
            {
                Mensagem = "Você não pode alterar sua própria função.";
                await CarregarUsuariosAsync();
                return Page();
            }

            if (Funcao != "Administrador" && Funcao != "Usuario")
            {
                Mensagem = "Função inválida.";
                await CarregarUsuariosAsync();
                return Page();
            }

            var funcoesAtuais = await _userManager.GetRolesAsync(usuario);

            // Impedir a remoção do último administrador
            if (funcoesAtuais.Contains("Administrador") &&
                Funcao == "Usuario")
            {
                var administradores =
                    await _userManager.GetUsersInRoleAsync("Administrador");

                if (administradores.Count <= 1)
                {
                    Mensagem = "O sistema precisa ter pelo menos um administrador.";
                    await CarregarUsuariosAsync();
                    return Page();
                }
            }

            var remover = await _userManager.RemoveFromRolesAsync(
              usuario,
             funcoesAtuais);

            if (!remover.Succeeded)
            {
                Mensagem = string.Join(
                    " | ",
                    remover.Errors.Select(erro => erro.Description)
                );

                await CarregarUsuariosAsync();
                return Page();
            }

            var adicionar = await _userManager.AddToRoleAsync(
                usuario, Funcao);

            if (!adicionar.Succeeded)
            {
                Mensagem = "Erro ao atribuir a nova função.";
                await CarregarUsuariosAsync();
                return Page();
            }

            TempData["Mensagem"] = "Função atualizada com sucesso!";

            return RedirectToPage();
        }

        private async Task CarregarUsuariosAsync()
        {
            Usuarios.Clear();

            var usuarios = await _userManager.Users
                .OrderBy(u => u.NomeCompleto)
                .ToListAsync();

            foreach (var usuario in usuarios)
            {
                var funcoes = await _userManager.GetRolesAsync(usuario);

                Usuarios.Add(new UsuarioItem
                {
                    Id = usuario.Id,
                    Nome = usuario.NomeCompleto,
                    Email = usuario.Email ?? "",
                    Funcao = funcoes.FirstOrDefault() ?? "Sem função"
                });
            }
        }

        public class UsuarioItem
        {
            public string Id { get; set; } = "";
            public string Nome { get; set; } = "";
            public string Email { get; set; } = "";
            public string Funcao { get; set; } = "";
        }
    }
}