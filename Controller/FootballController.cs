using JobApi.Data;
using JobApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controller;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class FootballController : ControllerBase
{
    private readonly FootballLeagueDbContext _context;
    public FootballController(FootballLeagueDbContext context)
    {
        _context = context;
    }

    [HttpGet("league/{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var league = await _context.Leagues
            .FirstOrDefaultAsync(l => l.Id == id);

        if (league == null)
            return NotFound();

        return Ok(league);
    }
    [HttpGet("league/")]
    public async Task<IActionResult> Get()
    {
        var league = await _context.Leagues
            .ToListAsync();


        return Ok(league);
    }

    [HttpPost("league")]
    public async Task<IActionResult> AddLeague(League league)
    {
        _context.Leagues.Add(new League{Name =  league.Name});
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get),new {id =  league.Id}, league);
    }
    [HttpGet("league/{id}/teams")]
    public async Task<IActionResult> GetTeams(int id)
    {
        var teams = await _context.Teams
            .Where(t => t.LeagueId == id)
            .ToListAsync();

        if (!teams.Any())
            return NotFound();

        return Ok(teams);
    }
    [HttpGet]
    public async Task<IActionResult> getTeams1()
    {
        var teams = await _context.Teams
            .ToListAsync();

        if (!teams.Any())
            return NotFound();

        return Ok(teams);
    }

    [HttpPost("Teams")]
    public async Task<IActionResult> createTeam(String name,int league_id)
    {
        League league = await  _context.Leagues.Where(l => l.Id == league_id).FirstOrDefaultAsync();
        var team = new Teams() { LeagueId = league.Id, Name = name ,League = league };
        await  _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTeams), new {id = team.Id}, team);
    }
    [HttpGet("LandT{id}")]
    public async Task<IActionResult> getLeagueAndTeams(int id)
    {
        var  league = await _context.Leagues.Select(s => s.Id == id).FirstOrDefaultAsync();
        var teamsList = await  _context.Teams .Include(t => t.League).Where(t => t.LeagueId == id).ToListAsync();
        return Ok(teamsList);
    }
    
}