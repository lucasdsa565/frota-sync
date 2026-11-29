using FrotaSync.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FrotaSync.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        [Required(ErrorMessage = "Informe seu nome.")]
        public string NomeCompleto { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Informe uma senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Confirme sua senha.")]
        [DataType(DataType.Password)]
        [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
        public string ConfirmarSenha { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var usuario = new ApplicationUser
            {
                NomeCompleto = NomeCompleto,
                UserName = Email,
                Email = Email
            };

            var resultado = await _userManager.CreateAsync(
                usuario, Senha);

            if (resultado.Succeeded)
            {
                // Atribuir automaticamente a função Usuario
                var resultadoFuncao = await _userManager.AddToRoleAsync(
                    usuario, "Usuario");

                if (!resultadoFuncao.Succeeded)
                {
                    foreach (var erro in resultadoFuncao.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            erro.Description);
                    }

                    // Remover a conta caso não consiga atribuir a função
                    await _userManager.DeleteAsync(usuario);

                    return Page();
                }

                await _signInManager.SignInAsync(
                    usuario, isPersistent: false);

                return RedirectToPage("/Index");
            }

            foreach (var erro in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, erro.Description);
            }

            return Page();
        }
    }
}