using Entity.Models.SecurityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Enums.Models;

namespace Entity.DTOs.ParametersModels.Notification
{
    public class NotificationDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public TypeNotification Type { get; set; }
        public string Content { get; set; }
        public DateTime Date { get; set; }
        public bool Read { get; set; } = false;

        // Claves Foraneas
        public int UserId { get; set; }
    }
}
