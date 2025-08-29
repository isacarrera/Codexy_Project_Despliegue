using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Repository.Implementations;
using Data.Repository.Interfaces.Specific;
using Entity.Context;
using Entity.Models.ParametersModule;
using Entity.Models.SecurityModule;
using Microsoft.Extensions.Logging;

namespace Data.Repository.Interfaces.Parameters
{
    public interface ICategory : IGenericData<CategoryItem> { }
}
