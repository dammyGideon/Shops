using JompShop.Application.Common;
using JompShop.Application.Features.Customers.DTOs;
using JompShop.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JompShop.Application.Features.Customers.Services
{
    public class CustomerTypeService : ICustomerTypeService
    {
        public CustomerTypeService() { }

        public List<CustomerTypeDto> GetCustomerTypesAsync()
        {
            return Enum.GetValues(typeof(CustomerType))
                .Cast<CustomerType>()
                .Select(ct => new CustomerTypeDto
                {
                    Name = ct.ToString(),
                    Description = ct.GetDescription() 
                })
                .ToList();
        }

        
    }
}
