using ChatApp.Models;

public interface IChatService
{
    Task AddChatAsync(Chats chat);                     // Create new chat
    Task<Chats?> GetChatByIdAsync(int chatId);        // Get chat by Id
    Task<IEnumerable<Chats>> GetUserChatsAsync(int userId); // Get all chats for a user
}
