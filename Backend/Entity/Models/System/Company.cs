using Entity.Models.Base;
using Entity.Models.SecurityModule;

namespace Entity.Models.System
{
    public class Company : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NIT { get; set; } = string.Empty;

        // Claves Foraneas
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // Propiedad de Navegacion Inversa
        public List<Branch> Branches { get; set; } = [];
    }
}