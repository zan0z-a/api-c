using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[ApiController] //controller 
[Route("api/[controller]")]
public class HelloController : ControllerBase // для подключения методов по типу Ok, BadRequest и тд
{
    [HttpGet]
    public IActionResult Hello()
    {
        return Ok("Привет");
    }

    [HttpGet("bad")]
    public IActionResult Bad()
    {
        return BadRequest("Ошибка");
    }

    [HttpGet("notfound")]
    public IActionResult NotFound()
    {
        return NotFound("Не найдено");
    }
}

//Ok          // 200 OK
//Created // 201 Created
//Accepted       // 202 Accepted

//BadRequest    // 400 Bad Request  
//Unauthorized   // 401 Unauthorized
//NotFound      // 404 Not Found
// Conflict      // 409 Conflict