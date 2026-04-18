using eCommerce.Core.DTO;
using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService=userService;
        }

        /// <summary>
        /// Register a new user account
        /// </summary>
        /// <param name="registerRequest">User registration details</param>
        /// <returns>Authentication response with JWT token</returns>
        /// <response code="200">Returns the authentication response with JWT token</response>
        /// <response code="400">If the registration request is invalid or registration fails</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            if (registerRequest == null)
            {
                return BadRequest("Invalid Registration");
            }
            AuthenticationResponse response = await _userService.Register(registerRequest);
            if (response == null)
            {
                return BadRequest(response);
            }
            return Ok(response);

        }

        /// <summary>
        /// Authenticate user and get JWT token
        /// </summary>
        /// <param name="request">User login credentials</param>
        /// <returns>Authentication response with JWT token</returns>
        /// <response code="200">Returns the authentication response with JWT token</response>
        /// <response code="400">If the login credentials are invalid or login fails</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> login(LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid Registration");
            }
            AuthenticationResponse response = await _userService.Login(request);
            if (response == null)
            {
                return BadRequest(response);
            }
            return Ok(response);

        }
    }
}
