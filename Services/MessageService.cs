using ChatApp.Models;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    public MessageService(IMessageRepository messageRepository) => _messageRepository = messageRepository;

    public async Task AddMessageAsync(Message message) => await _messageRepository.AddMessageAsync(message);

    public async Task<IEnumerable<Message>> GetMessagesByChatIdAsync(int chatId)
        => await _messageRepository.GetMessagesByChatIdAsync(chatId);
}
