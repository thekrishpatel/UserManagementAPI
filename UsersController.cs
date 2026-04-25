using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    /// <summary>
    /// Users API — full CRUD with validation.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;

        public UsersController(ILogger<UsersController> logger)
        {
            _logger = logger;
        }

        // ─────────────────────────────────────────
        // GET /api/users
        // ─────────────────────────────────────────
        /// <summary>Returns all users.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var users = UserStore.GetAll();
            _logger.LogInformation("GetAll: returned {Count} users.", users.Count);
            return Ok(users);
        }

        // ─────────────────────────────────────────
        // GET /api/users/{id}
        // ─────────────────────────────────────────
        /// <summary>Returns a single user by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var user = UserStore.GetById(id);
            if (user == null)
            {
                _logger.LogWarning("GetById: user with ID {Id} not found.", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            return Ok(user);
        }

        // ─────────────────────────────────────────
        // POST /api/users
        // ─────────────────────────────────────────
        /// <summary>Creates a new user.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult Create([FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create: validation failed. Errors: {Errors}",
                    string.Join("; ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)));
                return BadRequest(ModelState);
            }

            if (UserStore.EmailExists(user.Email))
            {
                _logger.LogWarning("Create: duplicate email attempted — {Email}.", user.Email);
                return Conflict(new { message = $"A user with email '{user.Email}' already exists." });
            }

            var created = UserStore.Add(user);
            _logger.LogInformation("Create: user created with ID {Id}.", created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // ─────────────────────────────────────────
        // PUT /api/users/{id}
        // ─────────────────────────────────────────
        /// <summary>Updates an existing user.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult Update(int id, [FromBody] User updated)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Update: validation failed for ID {Id}.", id);
                return BadRequest(ModelState);
            }

            if (UserStore.EmailExists(updated.Email, excludeId: id))
            {
                _logger.LogWarning("Update: duplicate email attempted — {Email}.", updated.Email);
                return Conflict(new { message = $"Another user with email '{updated.Email}' already exists." });
            }

            var result = UserStore.Update(id, updated);
            if (result == null)
            {
                _logger.LogWarning("Update: user with ID {Id} not found.", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            _logger.LogInformation("Update: user with ID {Id} updated successfully.", id);
            return Ok(result);
        }

        // ─────────────────────────────────────────
        // DELETE /api/users/{id}
        // ─────────────────────────────────────────
        /// <summary>Deletes a user by ID.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var deleted = UserStore.Delete(id);
            if (!deleted)
            {
                _logger.LogWarning("Delete: user with ID {Id} not found.", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            _logger.LogInformation("Delete: user with ID {Id} deleted.", id);
            return Ok(new { message = $"User with ID {id} deleted successfully." });
        }
    }
}
