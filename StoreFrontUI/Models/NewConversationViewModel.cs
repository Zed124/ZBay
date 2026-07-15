namespace StoreFrontUI.Models;

public class NewConversationViewModel
{
    public int ReceiverID { get; set; }

    public string MessageText { get; set; }

    public List<Customer> Customers { get; set; } = new();
}