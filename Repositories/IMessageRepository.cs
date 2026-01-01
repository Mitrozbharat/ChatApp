using ChatApp.Models;
using ChatApp.Models;

public interface IMessageRepository
{
    Task AddMessageAsync(Message message);
    Task<IEnumerable<Message>> GetMessagesByChatIdAsync(int chatId);
}
