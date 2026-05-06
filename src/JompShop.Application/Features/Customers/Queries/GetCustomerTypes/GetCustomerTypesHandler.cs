using JompShop.Application.Common;
using JompShop.Application.Features.Customers.DTOs;
using JompShop.Application.Features.Customers.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JompShop.Application.Features.Customers.Queries.GetCustomerTypes
{
    public class GetCustomerTypesHandler
    {
        private readonly ICustomerTypeService _customerTypeService;

        public GetCustomerTypesHandler(ICustomerTypeService customerTypeService)
        {
            _customerTypeService = customerTypeService;
        }


        public BaseResponse<List<CustomerTypeDto>> Handle()
        {
            var result = _customerTypeService.GetCustomerTypesAsync();
            return BaseResponse<List<CustomerTypeDto>>.Success(result,"Customer Type retrieved successfully");
        }
    }
}
