using DAL.Entities;
using DAL.Models;

namespace DAL.Services.Interfaces
{
    public interface IConversationService
    {
        Conversation SendMessage(int senderId, int receiverId, string messageText);
        List<ConversationListItemViewModel> GetUserConversations(int customerId);
        ConversationViewModel? GetConversationMessages(int conversationId, int currentUserId);
    }
}
