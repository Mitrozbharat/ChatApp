using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;
        public ChatsController(IChatService chatService) => _chatService = chatService;

        // POST: api/chats
        [HttpPost]
        public async Task<IActionResult> CreateChat([FromBody] Chats chat)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _chatService.AddChatAsync(chat);
            return Ok(new { message = "Chat created successfully", chatId = chat.ChatId });
        }

        // GET: api/chats/user/5
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserChats(int userId)
        {
            var chats = await _chatService.GetUserChatsAsync(userId);
            return Ok(chats);
        }

        // GET: api/chats/5
        [HttpGet("{chatId}")]
        public async Task<IActionResult> GetChatById(int chatId)
        {
            var chat = await _chatService.GetChatByIdAsync(chatId);
            if (chat == null) return NotFound();
            return Ok(chat);
        }
    }
}
