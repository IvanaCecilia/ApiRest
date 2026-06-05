using MiApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MyController : ControllerBase
{
   [HttpPost]
public IActionResult Create(Libro todo)
{
_autor.Add(todo);
return Created("", todo);
}
   
   
   [HttpGet]
public IActionResult Get(
[FromQuery] string titulo,
[FromQuery] int autor
{
return Ok(new
{
Titulo = titulo,
Autor = autor
});
}
}
