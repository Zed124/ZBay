namespace StoreFrontUI.Models;

public class NewConversationViewModel
{
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue, ErrorMessage = "Please select a customer.")]
    public int ReceiverID { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(2000)]
    [System.ComponentModel.DataAnnotations.Display(Name = "Message")]
    public string MessageText { get; set; }

    public List<Customer> Customers { get; set; } = new();
}
