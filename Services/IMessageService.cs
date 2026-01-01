using ChatApp.Models;

public interface IMessageService
{
    Task AddMessageAsync(Message message);               // Send/save a message
    Task<IEnumerable<Message>> GetMessagesByChatIdAsync(int chatId); // Get messages of a chat
}
