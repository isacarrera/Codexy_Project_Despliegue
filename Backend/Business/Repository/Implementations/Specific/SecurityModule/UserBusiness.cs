using AutoMapper;
using Business.Repository.Interfaces.Specific.SecurityModule;
using Data.Factory;
using Data.Repository.Interfaces.General;
using Data.Repository.Interfaces.Specific.SecurityModule;
using Data.Repository.Interfaces.Strategy;
using Entity.DTOs.SecurityModule.User;
using Entity.Models.SecurityModule;
using Microsoft.Extensions.Logging;
using Utilities.Exceptions;
using Utilities.Helpers;

namespace Business.Repository.Implementations.Specific.SecurityModule
{
    public class UserBusiness : 
        GenericBusinessDualDTO<User, UserDTO, UserOptionsDTO>, 
        IUserBusiness
    {

        private readonly IUserData _userData;
        private readonly IGeneral<User> _general;
            
        public UserBusiness(
            IDataFactoryGlobal factory,
            IGeneral<User> general,
            IDeleteStrategyResolver<User> deleteStrategyResolver,
            ILogger<User> logger, 
            IMapper mapper)
            : base(factory.CreateUserData(), deleteStrategyResolver, logger, mapper) 
        {
            _userData = factory.CreateUserData();
            _general = general;
        }

        // General 
        public async Task<IEnumerable<UserDTO>> GetAllTotalUsersAsync()
        {
            var active = await _general.GetAllTotalAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(active);
        }

        // Specific
        public async Task<UserDTO?> GetByUsernameAsync(string username)
        {
            var entity = await _userData.GetByUsernameAsync(username);
            return _mapper.Map<UserDTO>(entity);
        }

        protected override Task BeforeCreateMap(UserOptionsDTO dto, User entity)
        {
            ValidationHelper.ThrowIfEmpty(dto.Username, "Username");
            ValidationHelper.ThrowIfEmpty(dto.Password, "Password");
            ValidationHelper.EnsureValidId(dto.PersonId, "PersonId");

            entity.Password = PasswordHelper.Hash(dto.Password);
            return Task.CompletedTask;
        }

        protected override Task BeforeUpdateMap(UserOptionsDTO dto, User entity)
        {
            ValidationHelper.ThrowIfEmpty(dto.Username, "Username");
            ValidationHelper.EnsureValidId(dto.PersonId, "PersonId");

            if (!string.IsNullOrWhiteSpace(dto.Password))
                entity.Password = PasswordHelper.Hash(dto.Password);

            return Task.CompletedTask;
        }

        protected override async Task ValidateBeforeCreateAsync(UserOptionsDTO dto)
        {
            var existing = await _data.GetAllAsync();
            if (existing.Any(f => StringHelper.EqualsNormalized(f.Username, dto.Username)))
                throw new ValidationException("Name", $"Ya existe un User con el Username '{dto.Username}'.");

            if (existing.Any(e => e.PersonId == dto.PersonId))
                throw new ValidationException("Combinación", "Ya existe una un User con el ID asociado de Person");
        }

        protected override async Task ValidateBeforeUpdateAsync(UserOptionsDTO dto, User existingEntity)
        {
            var others = await _data.GetAllAsync();

            if (!StringHelper.EqualsNormalized(existingEntity.Username, dto.Username))
            {
                
                if (others.Any(e => e.Id != dto.Id && StringHelper.EqualsNormalized(e.Username, dto.Username)))
                    throw new ValidationException("Name", $"Ya existe un User con el Username '{dto.Username}'.");
            }

            if (dto.PersonId != existingEntity.PersonId)
            {
                var existing = await _data.GetAllAsync();
                if (existing.Any(e => e.PersonId == dto.PersonId))
                    throw new ValidationException("Combinación", "Ya existe una un User con el ID asociado de Person");
            }
        }
    }
}