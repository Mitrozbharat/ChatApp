using ChatApp.Models;
using ChatApp.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    // GET all users
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    // GET user by ID (only integers)
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _userService.GetUserAsync(id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    // POST register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var chat = new Users
        {
            Username = dto.Username,
            Email=dto.Email,
            PasswordHash=dto.PasswordHash,
            CreatedAt = DateTime.UtcNow,
            Messages = new List<Message>(),        // initialize
            ChatMembers = new List<ChatMember>()   // initialize
        };

        await _userService.CreateUserAsync(chat);
        return Ok(new { message = "User registered successfully", userId = chat.UserId });
    }
}
