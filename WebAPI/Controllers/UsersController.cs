using Microsoft.AspNetCore.Mvc;
using Services;
using Entities;
using AutoMapper;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserService _usersService;
        IStrongPasswordService _strongPasswordService;
        ILogger<UsersController> _logger;
        IMapper _mapper;

        IConfiguration _configuration;
        public UsersController(IUserService usersService, IStrongPasswordService strongPasswordService, IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper)
        {
            _usersService = usersService;
            _strongPasswordService = strongPasswordService;
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
        }
        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> Get(int id)
        {
            User user = await _usersService.GetUser(id);
            if (user == null)
                return NotFound();
            UserResponseDTO userResponseDTO = _mapper.Map<UserResponseDTO>(user);
            return Ok(userResponseDTO);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserResponseDTO>> Post([FromBody] UserRequestDTO userRequestDTO)
        {
            int score = int.Parse(_configuration["StrongPasswordScore:Developer"]);
            if (_strongPasswordService.GetStrongPassword(userRequestDTO.Password).Score > (score!=null?score:4))
            {
                User user = _mapper.Map<UserRequestDTO, User>(userRequestDTO);
                user = await _usersService.AddUser(user);
                UserResponseDTO userResponseDTO = _mapper.Map<User, UserResponseDTO>(user);
                _logger.LogInformation($"Added attempted with user name: {user.Email}, name: {user.FirstName} {user.LastName} ");
                return CreatedAtAction(nameof(Get), new { id = user.Id }, userResponseDTO);
            }
            else
                return BadRequest();
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserResponseDTO>> Post([FromBody] LoginUserRequestDTO loginUserRequestDTO)
        {
            LoginUser loginUser = _mapper.Map<LoginUserRequestDTO, LoginUser>(loginUserRequestDTO);
            var user = await _usersService.GetUser(loginUser);
            if (user == null)
                return NoContent();
            UserResponseDTO userDTO = _mapper.Map<User, UserResponseDTO>(user);
            _logger.LogInformation($"Login attempted with user name: {loginUser.Email} ");
            return Ok(userDTO);
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UserRequestDTO updateUserDTODetails)
        {
            int score = int.Parse(_configuration["StrongPasswordScore:Developer"]);
            if (_strongPasswordService.GetStrongPassword(updateUserDTODetails.Password).Score > score)
            {
                User updateUserDetails = _mapper.Map<UserRequestDTO, User>(updateUserDTODetails);
                await _usersService.UpdateUser(id, updateUserDetails);
                _logger.LogInformation($"Added attempted to user number {id}: email: {updateUserDetails.Email}, name: {updateUserDetails.FirstName} {updateUserDetails.LastName} ");
                return Ok();
            }
            return BadRequest();
        }

       
    }
}
