using DAL.Entities;
using DAL.Models;

namespace DAL.Services.Interfaces
{
    public interface IConversationService
    {
        Conversation GetConversation(int currentUserId, int otherUserId);
        void SendMessage(int senderId, int receiverId, string messageText);
        List<ConversationListItemViewModel> GetUserConversations(int customerId);
        List<MessageViewModel> GetMessages(int conversationId, int currentUserId);
    }
}