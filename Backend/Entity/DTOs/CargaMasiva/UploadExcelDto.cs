using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.CargaMasiva
{
    public class UploadExcelDto
    {
        [Required]
        public IFormFile File { get; set; }

        [Required]
        public int ZoneId { get; set; }
    }
}
