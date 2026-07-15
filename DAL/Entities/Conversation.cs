using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities;

public class Conversation
{
    public int ID { get; set; }

    public int User1ID { get; set; }

    public virtual Customer User1 { get; set; }

    public int User2ID { get; set; }

    public virtual Customer User2 { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
