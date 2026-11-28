using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceTracker.Contracts.Interfaces
{
    public interface IHasServices
    {
        IEnumerable<SelectListItem> Services { get; set; }
    }
}