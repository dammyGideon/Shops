using JompShop.Application.Features.Customers.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JompShop.Application.Features.Customers.Services
{
    public interface ICustomerTypeService
    {
        /// <summary>
        /// Retrieves a list of all customer types.
        /// </summary>
        /// <returns>A list of customer type names.</returns>
        List<CustomerTypeDto> GetCustomerTypesAsync();
    }
}
