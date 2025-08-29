namespace Entity.DTOs.System.Company
{
    public class CompanyConsultDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NIT { get; set; } = string.Empty;
        public int OwnerUserId { get; set; }
        public string OwnerUserName { get; set; } = string.Empty;
    }
}
