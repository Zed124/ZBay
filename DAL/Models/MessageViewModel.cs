namespace DAL.Models;

public class MessageViewModel
{
    public int ID { get; set; }

    public int SenderID { get; set; }

    public string SenderName { get; set; }

    public string MessageText { get; set; }

    public DateTime SentDate { get; set; }

    public bool IsRead { get; set; }

    public bool IsMine { get; set; }
}
