using Microsoft.AspNetCore.Identity;

namespace FrotaSync.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
    }
}