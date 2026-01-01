using ChatApp.API;
using ChatApp.Models;

public interface IChatRepository
{
    Task<Chats?> GetChatByIdAsync(int chatId);
    Task AddChatAsync(Chats chat);
    Task<IEnumerable<Chats>> GetUserChatsAsync(int userId);
}
