using AutoMapper;
using Business.Repository.Interfaces.Specific.ParametersModule;
using Business.Repository.Interfaces.Specific.System;
using Data.Factory;
using Data.Repository.Interfaces.General;
using Data.Repository.Interfaces.Strategy;
using Entity.DTOs.ParametersModels.Notification;
using Entity.DTOs.System;
using Entity.Models.ParametersModule;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Helpers;

namespace Business.Repository.Implementations.Specific.ParametersModule
{
    public class NotificationBusiness :
        GenericBusinessSingleDTO<Notification, NotificationDTO>,
        INotificationBusiness
    {

        private readonly IGeneral<Notification> _general;
        public NotificationBusiness(
            IDataFactoryGlobal factory,
            IGeneral<Notification> general,
            IDeleteStrategyResolver<Notification> deleteStrategyResolver,
            ILogger<Notification> logger,
            IMapper mapper)
            : base(factory.CreateNotification(), deleteStrategyResolver, logger, mapper)
        {
            _general = general;
        }

        //General 
        public async Task<IEnumerable<NotificationDTO>> GetAllTotalNotificationAsync()
        {
            var active = await _general.GetAllTotalAsync();
            return _mapper.Map<IEnumerable<NotificationDTO>>(active);
        }

        protected override Task BeforeCreateMap(NotificationDTO dto, Notification entity)
        {
            ValidationHelper.ThrowIfEmpty(dto.Title, "Name");
            return Task.CompletedTask;
        }

        protected override Task BeforeUpdateMap(NotificationDTO dto, Notification entity)
        {
            ValidationHelper.ThrowIfEmpty(dto.Title, "Name");
            return Task.CompletedTask;
        }

        protected override async Task ValidateBeforeCreateAsync(NotificationDTO dto)
        {
            var existing = await _data.GetAllAsync();
            if (existing.Any(e => StringHelper.EqualsNormalized(e.Title, dto.Title)))
                throw new ValidationException($"Ya existe un StateItem con el Name '{dto.Title}'.");
        }

        protected override async Task ValidateBeforeUpdateAsync(NotificationDTO dto, Notification existingEntity)
        {
            if (!StringHelper.EqualsNormalized(existingEntity.Title, dto.Title))
            {
                var others = await _data.GetAllAsync();
                if (others.Any(e => e.Id != dto.Id && StringHelper.EqualsNormalized(e.Title, dto.Title)))
                    throw new ValidationException($"Ya existe un StateItem con el Name '{dto.Title}'.");
            }
        }
    }
}
