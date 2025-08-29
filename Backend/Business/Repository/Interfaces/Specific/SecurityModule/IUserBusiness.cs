using Entity.DTOs.SecurityModule.User;

namespace Business.Repository.Interfaces.Specific.SecurityModule
{
    public interface IUserBusiness : IGenericBusiness<UserDTO, UserOptionsDTO>
    {
        // General
        Task<IEnumerable<UserDTO>> GetAllTotalUsersAsync();

        // Especific
        Task<UserDTO?> GetByUsernameAsync(string username);
    }
}