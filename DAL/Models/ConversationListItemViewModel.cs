namespace DAL.Models;

public class ConversationListItemViewModel
{
    public int ConversationID { get; set; }

    public int OtherUserID { get; set; }

    public string OtherUserName { get; set; }

    public string LastMessage { get; set; }

    public DateTime LastMessageDate { get; set; }

    public bool HasUnreadMessages { get; set; }
}
