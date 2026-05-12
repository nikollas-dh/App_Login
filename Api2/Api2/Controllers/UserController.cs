using Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ComXContext ctx;

        public UserController(ComXContext ctx)
        {
            this.ctx = ctx;
        }

        //[HttpGet]
        //public IActionResult Get()
        //{
        //    return Ok(ctx.Users);
        //}
        [HttpPost("login")]
        public IActionResult Login([FromBody] User usuario)
        {
            try
            {
                var userLogin = ctx.Users.FirstOrDefault(u => u.Username == usuario.Username && u.Password == usuario.Password);
                if (userLogin == null) {
                    return NotFound("Email ou senha incorretos");
                }
                return Ok(userLogin);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("lista/{id:long}")]
        public IActionResult Lista([FromRoute]long id)
        {
            var list = ctx.Items.Where(u=>u.UserId == id)
                .Select(u=> new
                {
                    Title = u.Title,
                    Capacity = u.Capacity,
                    Tipe = u.ItemType.Name,
                    Areas = u.Area.Name
                }).ToList();

            return Ok(list);
        }
    }
}
