using ChatApp.Models;

public class ChatService : IChatService
{
    private readonly IChatRepository _chatRepository;
    public ChatService(IChatRepository chatRepository) => _chatRepository = chatRepository;

    public async Task AddChatAsync(Chats chat) => await _chatRepository.AddChatAsync(chat);

    public async Task<Chats?> GetChatByIdAsync(int chatId) => await _chatRepository.GetChatByIdAsync(chatId);

    public async Task<IEnumerable<Chats>> GetUserChatsAsync(int userId) => await _chatRepository.GetUserChatsAsync(userId);
}
