namespace JobApi.Controller;
using Microsoft.AspNetCore.Mvc;
using JobApi.Data;
using JobApi.Models;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{

    private readonly AppDbContext _context;

    public JobsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id}")]
    public IActionResult GetJobById(int id)
    {
        var job = _context.Jobs.Find(id);
        return Ok(job);
    }

    [HttpGet]
    public IActionResult GetJobs()
    {
        var jobs = _context.Jobs.ToList();
        return Ok(jobs);
    }

    [HttpPost]
    public IActionResult CreateJob(Job job)
    {
        _context.Jobs.Add(job);
        _context.SaveChanges();
        return Ok(job);
    }
}