using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors; 
using user_management_server.Models;

namespace user_management_server.Controllers
{
    [EnableCors(origins: "http://localhost:4200", headers: "*", methods: "*")]
    public class UsersController : ApiController
    {
        private static List<User> _users = new List<User>
        {
         new User { Id = 10, Name = "Chaya Schwartz" },
         new User { Id = 20, Name = "Malka Geduld" }
        };

        [HttpGet]
        public IHttpActionResult Get()
        {
            return Ok(_users);
        }

        [HttpPost]
        public IHttpActionResult Post([FromBody] User user)
        {
        if (user == null)
        {
           return BadRequest("Data is null");
        }
            if (string.IsNullOrWhiteSpace(user.Name) || user.Name.Length < 2 || user.Id <= 0)
            {
                return BadRequest("Invalid User data. Name must be 2+ characters and ID must be positive.");
            }
            _users.Add(user);                    
           System.Diagnostics.Debug.WriteLine($"User Received: ID={user.Id}, Name={user.Name}");

           return CreatedAtRoute("DefaultApi", new { id = user.Id }, user);
        }

    }
}