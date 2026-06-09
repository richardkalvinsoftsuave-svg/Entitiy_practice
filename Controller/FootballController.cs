using JobApi.Data;
using JobApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
namespace JobApi.Controller;
using Microsoft.AspNetCore.Mvc;
using JobApi.Dto;
using JobApi.Settings;
using System.Net.Security;

[ApiController]
[Route("api/[controller]")]
public class FootballController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly MySettings _settings;
    private readonly FootballLeagueDbContext _context;
    public FootballController(FootballLeagueDbContext context,IConfiguration config,IOptions<MySettings>options)
    {
        _settings = options.Value;
        _context = context;
        _configuration = config;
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
    [HttpGet("/getTeam1")]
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

    [HttpPut("Teams/{id}")]
    public async Task<IActionResult> UpdateTeams(int id, Teams team ,int  league_id)
    {
        League league = await _context.Leagues.Where(l => l.Id == league_id).FirstOrDefaultAsync();
        team.LeagueId = league_id;
        team.League = league;
        _context.Teams.Update(team);
        await _context.SaveChangesAsync();
        return Ok(team);
    }

    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllType()
    {
        var first = await _context.Leagues.Include(l => l.Teams).FirstAsync();
        var single = await _context.Leagues.Include(l => l.Teams).SingleOrDefaultAsync(u => u.Id == first.Id);
        //var teams = from i in _context.Teams select i;
        //foreach (var team in teams)
        //{
        //    team.TeamLead_name = "UnKnown";
        //}
        var League_Dto_One = new LeagueDto
        {
            Id = first.Id,
            Name = first.Name,
            TeamNames = first.Teams.Select(t => new TeamDto
            {
                Id = t.Id,
                Name = t.Name,
                TeamLeadName = t.TeamLead_name ?? "Unknown"
            }).ToList()
        };
        await _context.SaveChangesAsync();
        var response = new Dictionary<string, LeagueDto>
        {
            { "first", League_Dto_One },
            
        };

        return Ok(response);
    }

    [HttpGet("addEverySingle")]
    public async Task<IActionResult> AddEverySingle(int team_id,string coach_name)
    {
        
        var team = await _context.Teams.Where(t => t.Id == team_id).FirstOrDefaultAsync();
        var coach = await _context.Coaches.AddAsync(new Coach(){Name =  coach_name , TeamId = team.Id ,Team =  team });
        await _context.SaveChangesAsync();
        string val = coach.Entity.Name;
        
        return Ok(val);
    }

    [HttpGet("getVariables")]
    public async Task<IActionResult> GetVariable()
    {
        var url = _settings.apiUrl;
        var timeOut = _configuration.GetValue<int>("MySettings:timeout");

        return Ok($"url : {url} and timeOut {timeOut}");
    }
    
}