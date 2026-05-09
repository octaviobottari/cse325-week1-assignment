using Microsoft.AspNetCore.Mvc;
using PizzaApi.Models;

namespace PizzaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzaController : ControllerBase
{
    private static List<Pizza> _pizzas = new List<Pizza>
    {
        new Pizza { Id = 1, Name = "Margherita", Size = "Medium", Price = 10.99m },
        new Pizza { Id = 2, Name = "Pepperoni", Size = "Large", Price = 12.99m },
        // Additional record (required)
        new Pizza { Id = 3, Name = "Hawaiian", Size = "Small", Price = 8.99m }
    };

    [HttpGet]
    public ActionResult<List<Pizza>> GetAll() => Ok(_pizzas);

    [HttpGet("{id}")]
    public ActionResult<Pizza> GetById(int id)
    {
        var pizza = _pizzas.FirstOrDefault(p => p.Id == id);
        return pizza == null ? NotFound() : Ok(pizza);
    }

    [HttpPost]
    public ActionResult<Pizza> Create(Pizza newPizza)
    {
        newPizza.Id = _pizzas.Max(p => p.Id) + 1;
        _pizzas.Add(newPizza);
        return CreatedAtAction(nameof(GetById), new { id = newPizza.Id }, newPizza);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Pizza updatedPizza)
    {
        var existing = _pizzas.FirstOrDefault(p => p.Id == id);
        if (existing == null) return NotFound();
        existing.Name = updatedPizza.Name;
        existing.Size = updatedPizza.Size;
        existing.Price = updatedPizza.Price;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var pizza = _pizzas.FirstOrDefault(p => p.Id == id);
        if (pizza == null) return NotFound();
        _pizzas.Remove(pizza);
        return NoContent();
    }
}