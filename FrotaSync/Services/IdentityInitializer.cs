using Microsoft.AspNetCore.Identity;

namespace FrotaSync.Services
{
    public class IdentityInitializer
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public IdentityInitializer(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task InitializeAsync()
        {
            string[] funcoes = { "Administrador", "Usuario" };

            foreach (var funcao in funcoes)
            {
                if (!await _roleManager.RoleExistsAsync(funcao))
                {
                    await _roleManager.CreateAsync(new IdentityRole(funcao));
                }
            }
        }
    }
}