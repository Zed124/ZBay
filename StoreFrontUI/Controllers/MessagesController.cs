using DAL;
using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using StoreFrontUI.Controllers;
using StoreFrontUI.Models;
namespace WebApplication2.Controllers;

public class MessagesController : BaseController
{
    private readonly IConversationService _conversationService;
    private readonly AppDbContext _context;

    public MessagesController(IConversationService conversationService, AppDbContext context)
    {
        _conversationService = conversationService;
        _context = context;
    }

    public IActionResult Index()
    {
        int customerId = GetCustomerId();

        var conversations =
            _conversationService.GetUserConversations(customerId);

        return View(conversations);
    }

    public IActionResult Conversation(int id)
    {
        int customerId = GetCustomerId();

        var messages =
            _conversationService.GetMessages(id, customerId);

        return View(messages);
    }

    [HttpPost]
    public IActionResult Send(int receiverId, string messageText)
    {
        int customerId = GetCustomerId();

        _conversationService.SendMessage(
            customerId,
            receiverId,
            messageText);

        return RedirectToAction(nameof(Index));
    }

    public IActionResult New()
    {
        int customerId = GetCustomerId();

        var model = new NewConversationViewModel();

        model.Customers = _context.Customer
            .Where(x => x.Id != customerId)
            .OrderBy(x => x.FirstName)
            .ToList();

        return View(model);
    }

}
