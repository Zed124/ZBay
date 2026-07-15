using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models;

    public class ConversationViewModel
    {
        public int ConversationID { get; set; }
    
        public int ReceiverID { get; set; }
    
        public string ReceiverName { get; set; }
    
        public List<MessageViewModel> Messages { get; set; } = new();
    }
