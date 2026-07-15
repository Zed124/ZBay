using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities;

public class Message
{
    public int ID { get; set; }

    public int ConversationID { get; set; }

    public virtual Conversation Conversation { get; set; }

    public int SenderID { get; set; }

    public virtual Customer Sender { get; set; }

    public string MessageText { get; set; }

    public DateTime SentDate { get; set; }

    public bool IsRead { get; set; }
}
