
using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;
        public MessagesController(IMessageService messageService) => _messageService = messageService;

        // POST: api/messages
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] Message message)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _messageService.AddMessageAsync(message);
            return Ok(new { message = "Message sent successfully", messageId = message.MessageId });
        }

        // GET: api/messages/chat/5
        [HttpGet("chat/{chatId}")]
        public async Task<IActionResult> GetMessagesByChat(int chatId)
        {
            var messages = await _messageService.GetMessagesByChatIdAsync(chatId);
            return Ok(messages);
        }
    }
}
