using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace JompShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
    }
}


//JompShop.Application
// ├── Features
// │    └── Users
// │         ├── Commands
// │         │     └── RegisterUser
// │         │           ├── RegisterUserCommand.cs
// │         │           └── RegisterUserHandler.cs
// │         ├── Queries
// │         └── DTOs


//JompShop.Application
// ├── Common
// │     └── BaseResponse.cs


//JompShop.Application
// ├── Features
// │    └── Users
// │         └── Commands
// │              └── RegisterUser
// │                   ├── RegisterUserCommand.cs
// │                   └── RegisterUserHandler.cs
// │
// ├── Common
// │     └── BaseResponse.cs
// │
// ├── Interfaces
// │     └── IAppDbContext.cs