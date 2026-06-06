
namespace JobApi.Controller;
using Microsoft.AspNetCore.Mvc;
using JobApi.Data;
using JobApi.Models;

[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{

    private readonly AppDbContext _context;
    public PersonController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet("{id}")]
    public IActionResult GetPerson(int id)
    {
        var person = _context.Persons.Find(id);
        return Ok(person);
    }
    [HttpGet]
    public IActionResult GetPersons()
    {
        var persons = _context.Persons.ToList();
        return Ok(persons);
    }

    [HttpPost]
    public IActionResult CreatePerson(Person person)
    {
        _context.Persons.Add(person);
        _context.SaveChanges();
        return Ok(person);
    }
}