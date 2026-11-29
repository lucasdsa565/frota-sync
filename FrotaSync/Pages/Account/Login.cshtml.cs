using FrotaSync.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FrotaSync.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public LoginModel(SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty]
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Informe sua senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [BindProperty]
        public bool LembrarMe { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var resultado = await _signInManager.PasswordSignInAsync(
                Email,
                Senha,
                LembrarMe,
                lockoutOnFailure: true
            );

            if (resultado.Succeeded)
                return RedirectToPage("/Index");

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Sua conta foi bloqueada temporariamente por excesso de tentativas. Tente novamente em 5 minutos."
                );

                return Page();
            }

            ModelState.AddModelError(
                string.Empty,
                "E-mail ou senha incorretos."
            );

            return Page();
        }
    }
}