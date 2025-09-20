using Microsoft.AspNetCore.Mvc;
using McpTodoServer.ContainerApp.Models;

namespace McpTodoServer.ContainerApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MonkeysController : ControllerBase
{
    private static readonly List<Monkey> Monkeys = new()
    {
        new Monkey { Id = 1, Name = "George", Age = 5, Species = "Capuchin" },
        new Monkey { Id = 2, Name = "Bella", Age = 3, Species = "Macaque" },
        new Monkey { Id = 3, Name = "Max", Age = 7, Species = "Howler" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Monkey>> GetMonkeys()
    {
        return Ok(Monkeys);
    }
}