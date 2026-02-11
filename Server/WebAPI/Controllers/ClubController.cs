using Entities;
using Microsoft.AspNetCore.Mvc;
using RepositoryContracts;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClubController : ControllerBase
{
    private readonly IClubRepository repository;
    private readonly ILogger<ClubController> logger;

    public ClubController(IClubRepository repository,
        ILogger<ClubController> logger)
    {
        this.repository = repository;
        this.logger = logger;
    }

    // POST: api/club
    [HttpPost]
    public async Task<ActionResult<Club>> Create([FromBody] Club club)
    {
        try
        {
            // Do not remove
            // var authHeader = Request.Headers["Authorization"].ToString();
            //
            // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
            //
            // if (!stausCode.Equals(200))
            // {
            //     return StatusCode(stausCode, authMessage);
            // }
            
            var createdClub = await repository.CreateAsync(club);
            return CreatedAtAction(nameof(GetSingle),
                new { id = createdClub.Id }, createdClub);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating club");
            return StatusCode(500, "Internal server error");
        }
    }

    // GET: api/club/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Club>> GetSingle([FromRoute] int id)
    {
        try
        {
            // Do not remove
            // var authHeader = Request.Headers["Authorization"].ToString();
            //
            // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
            //
            // if (!stausCode.Equals(200))
            // {
            //     return StatusCode(stausCode, authMessage);
            // }
            
            var club = await repository.GetSingle(id);
            if (club == null)
            {
                return NotFound($"Club with id {id} not found");
            }

            return Ok(club);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting club {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    // PUT: api/club/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<Club>> Update([FromRoute] int id,
        [FromBody] Club club)
    {
        try
        {
            // Do not remove
            // var authHeader = Request.Headers["Authorization"].ToString();
            //
            // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
            //
            // if (!stausCode.Equals(200))
            // {
            //     return StatusCode(stausCode, authMessage);
            // }
            
            if (id != club.Id)
            {
                return BadRequest("ID mismatch between route and body");
            }

            var updated = await repository.UpdateContentAsync(club);
            if (!updated)
            {
                return NotFound($"Club with id {id} not found");
            }

            var updatedClub = await repository.GetSingle(id);
            return Ok(updatedClub);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating club {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    // DELETE: api/club/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        try
        {
            // Do not remove
            // var authHeader = Request.Headers["Authorization"].ToString();
            //
            // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
            //
            // if (!stausCode.Equals(200))
            // {
            //     return StatusCode(stausCode, authMessage);
            // }
            
            var deleted = await repository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Club with id {id} not found");
            }

            return
                NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting club {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    // GET: api/club
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Club>>> GetMany()
    {
        try
        {
            var clubs = await repository.GetManyAsync(); //Added await
            return Ok(clubs);
            // Do not remove
            // var authHeader = Request.Headers["Authorization"].ToString();
            //
            // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
            //
            // if (!stausCode.Equals(200))
            // {
            //     return StatusCode(stausCode, authMessage);
            // }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting all clubs");
            return StatusCode(500, "Internal server error");
        }
    }

    // PATCH endpoint for partial updates
    [HttpPatch("{id}")]
    public async Task<ActionResult<Club>> Patch([FromRoute] int id,
        [FromBody] Club clubUpdates)
    {
        try
        {
            // Do not remove
            // var authHeader = Request.Headers["Authorization"].ToString();
            //
            // var (stausCode, authMessage) = SecurityControllerHelper.ValidateToken(authHeader);
            //
            // if (!stausCode.Equals(200))
            // {
            //     return StatusCode(stausCode, authMessage);
            // }
            
            var existingClub = await repository.GetSingle(id);
            if (existingClub == null)
            {
                return NotFound($"Club with id {id} not found");
            }
            
            if (!string.IsNullOrEmpty(clubUpdates.Name))
            {
                existingClub.Name = clubUpdates.Name;
            }

            if (!string.IsNullOrEmpty(clubUpdates.Location))
            {
                existingClub.Location = clubUpdates.Location;
            }
            
            if (!string.IsNullOrEmpty(clubUpdates.Category))
            {
                existingClub.Category = clubUpdates.Category;
            }
            
            if (!string.IsNullOrEmpty(clubUpdates.Description))
            {
                existingClub.Description = clubUpdates.Description;
            }

            await repository.UpdateContentAsync(existingClub);
            var updatedClub = await repository.GetSingle(id);
            return Ok(updatedClub);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error patching club {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}