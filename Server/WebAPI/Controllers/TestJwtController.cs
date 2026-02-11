using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestJwtController : ControllerBase
{
    //Get
    [HttpGet]
    public IActionResult TestToken()
    {
        
        // Every method on the controller must start with this line as it has the context of the request
        var authHeader = Request.Headers["Authorization"].ToString();
        
        // We pass the JWT token for validation.
        // In case you have got any status code other than 200, you should just return what you have got.
        // In this case Authentication failed and the system should not even try to retreived/change any data
        // in the database
        var (stausCode, message) = SecurityControllerHelper.ValidateToken(authHeader);
        
        return StatusCode(stausCode, message);
    }
}