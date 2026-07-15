using DAL;
using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFrontUI.Controllers;
using StoreFrontUI.Models;
namespace WebApplication2.Controllers;

[Authorize]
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

        var conversation =
            _conversationService.GetConversationMessages(id, customerId);

        if (conversation == null)
            return NotFound();

        return View(conversation);
    }

    [HttpPost]
    public IActionResult Send(int receiverId, string messageText)
    {
        int customerId = GetCustomerId();

        var conversation = _conversationService.SendMessage(customerId, receiverId, messageText);

        return RedirectToAction(nameof(Conversation), new
        {
            id = conversation.ID
        });
    }

    public IActionResult New()
    {
        int customerId = GetCustomerId();

        var model = new NewConversationViewModel();

        model.Customers = _context.Customer
            .Where(x => x.Id != customerId && x.IsActive)
            .OrderBy(x => x.FirstName)
            .ToList();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult New(NewConversationViewModel model)
    {
        int customerId = GetCustomerId();

        bool customerExists = _context.Customer
            .Any(x => x.Id == model.ReceiverID && x.Id != customerId && x.IsActive);

        if (!customerExists)
            ModelState.AddModelError(nameof(model.ReceiverID), "Please select a valid customer.");

        if (!ModelState.IsValid)
        {
            model.Customers = _context.Customer
                .Where(x => x.Id != customerId && x.IsActive)
                .OrderBy(x => x.FirstName)
                .ToList();

            return View(model);
        }

        var conversation = _conversationService.SendMessage(
            customerId,
            model.ReceiverID,
            model.MessageText.Trim());

        return RedirectToAction(nameof(Conversation), new { id = conversation.ID });
    }

}
