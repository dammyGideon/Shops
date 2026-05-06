using JompShop.Application.Features.Customers.Queries.GetCustomerTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;

namespace JompShop.API.Controllers
{
 
    public class CustomerController : BaseController
    {
        private readonly GetCustomerTypesHandler _handler;
        public CustomerController(GetCustomerTypesHandler getCustomerTypesHandler)
        {
            _handler = getCustomerTypesHandler;
        }

        [HttpGet("types")]
        public IActionResult GetCustomerTypes()
        {
            var response = _handler.Handle();

            if (!response.IsSuccess)
                return BadRequest(response);

            return Ok(response);
        }

    }
}
