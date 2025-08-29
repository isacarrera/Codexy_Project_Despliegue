using Data.Repository.Interfaces.Parameters;
using Data.Repository.Interfaces.Specific.ParametersModule;
using Entity.Context;
using Entity.Models.ParametersModule;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repository.Implementations.Specific.ParametersModule
{
    public class NotificationData : GenericData<Notification>, INotification
    {
        public NotificationData(AppDbContext context, ILogger<Notification> logger) : base(context, logger) { }
    }
}
