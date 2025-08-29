using Entity.DTOs.ParametersModels.Notification;
using Entity.DTOs.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Repository.Interfaces.Specific.ParametersModule
{
    public interface INotificationBusiness : IGenericBusiness<NotificationDTO, NotificationDTO>
    {
        // General
        Task<IEnumerable<NotificationDTO>> GetAllTotalNotificationAsync();
    }
}
