using Microsoft.AspNetCore.Mvc;
using MyRecipeBook.Communication.Requests;

namespace MyRecipeBook.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : Controller
{
    [HttpPost]
    public IActionResult Register([FromBody] RequestRegisterUserAccountJson userRequest)
    {
        //Registro a conta de uma pessoa
        
        return Created();
    }
}