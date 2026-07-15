using DAL.Entities;
using DAL.Models;
using DAL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services
{
    public class ConversationService : IConversationService
    {
        private readonly AppDbContext _context;

        public ConversationService(AppDbContext context)
        {
            _context = context;
        }

        public Conversation GetConversation(int currentUserId, int otherUserId)
        {
            var conversation = _context.Conversations.FirstOrDefault(x =>

                (x.User1ID == currentUserId && x.User2ID == otherUserId)

                ||

                (x.User1ID == otherUserId && x.User2ID == currentUserId)

            );

            if (conversation != null)
                return conversation;

            conversation = new Conversation
            {
                User1ID = currentUserId,
                User2ID = otherUserId,
                CreatedDate = DateTime.Now
            };

            _context.Conversations.Add(conversation);

            _context.SaveChanges();

            return conversation;
        }

        public void SendMessage(int senderId, int receiverId, string messageText)
        {
            var conversation = GetConversation(senderId, receiverId);

            var message = new Message
            {
                ConversationID = conversation.ID,
                SenderID = senderId,
                MessageText = messageText,
                SentDate = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);

            _context.SaveChanges();
        }

        public List<ConversationListItemViewModel> GetUserConversations(int customerId)
        {
            return _context.Conversations

                .Include(c => c.User1)
                .Include(c => c.User2)
                .Include(c => c.Messages)

                .Where(c =>
                    c.User1ID == customerId ||
                    c.User2ID == customerId)

                .Select(c => new ConversationListItemViewModel
                {
                    ConversationID = c.ID,

                    OtherUserID = c.User1ID == customerId
                        ? c.User2ID
                        : c.User1ID,

                    OtherUserName = c.User1ID == customerId
                        ? c.User2.FirstName + " " + c.User2.LastName
                        : c.User1.FirstName + " " + c.User1.LastName,

                    LastMessage = c.Messages
                        .OrderByDescending(m => m.SentDate)
                        .Select(m => m.MessageText)
                        .FirstOrDefault(),

                    LastMessageDate = c.Messages
                        .OrderByDescending(m => m.SentDate)
                        .Select(m => m.SentDate)
                        .FirstOrDefault(),

                    HasUnreadMessages = c.Messages.Any(m =>
                        !m.IsRead &&
                        m.SenderID != customerId)
                })

                .OrderByDescending(x => x.LastMessageDate)

                .ToList();
        }

        public List<MessageViewModel> GetMessages(int conversationId, int currentUserId)
        {
            return _context.Messages

                .Include(x => x.Sender)

                .Where(x => x.ConversationID == conversationId)

                .OrderBy(x => x.SentDate)

                .Select(x => new MessageViewModel
                {
                    ID = x.ID,

                    SenderID = x.SenderID,

                    SenderName = x.Sender.FirstName + " " + x.Sender.LastName,

                    MessageText = x.MessageText,

                    SentDate = x.SentDate,

                    IsMine = x.SenderID == currentUserId
                })

                .ToList();
        }
    }
}