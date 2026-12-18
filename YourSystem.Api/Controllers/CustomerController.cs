using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YourSystem.Domain.Features.CustomerFeature;

namespace YourSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult CustomerList([FromQuery] CustomerListRequest request)
        {
            var response = _customerService.CustomerList(request);
            return Ok(response);
        }

        [HttpGet("Edit")]
        public IActionResult CustomerCreate([FromQuery] CustomerEditRequest request)
        {
            var response = _customerService.CustomerCreate(request);
            return Ok(response);
        }
    }
}
