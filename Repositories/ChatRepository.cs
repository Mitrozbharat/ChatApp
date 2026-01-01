using ChatApp.API.Data;
using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

public class ChatRepository : IChatRepository
{
    private readonly ChatDbContext _context;
    public ChatRepository(ChatDbContext context) => _context = context;

    public async Task AddChatAsync(Chats chat)
    {
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();
    }

    public async Task<Chats?> GetChatByIdAsync(int chatId)
    {
        return await _context.Chats
            .Include(c => c.ChatMembers)
            .ThenInclude(cm => cm.User)
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.ChatId == chatId);
    }

    public async Task<IEnumerable<Chats>> GetUserChatsAsync(int userId)
    {
        return await _context.ChatMembers
            .Where(cm => cm.UserId == userId)
            .Select(cm => cm.Chat)
            .Include(c => c.Messages)
            .ToListAsync();
    }
}
