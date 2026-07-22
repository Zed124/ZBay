using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using StoreFrontUI.Controllers;

public class OrdersController : BaseController
{
    private readonly IOrderService _orderService;
    private readonly IReportService _reportService;

    public OrdersController(
        IOrderService orderService,
        IReportService reportService)
    {
        _orderService = orderService;
        _reportService = reportService;
    }

    public IActionResult Index()
    {
        int customerId = GetCustomerId();

        var orders = _orderService.GetOrders(customerId);

        return View(orders);
    }

    public IActionResult DownloadPdf()
    {
        int customerId = GetCustomerId();

        var pdf = _reportService.GenerateOrdersPdf(customerId);

        return File(
            pdf,
            "application/pdf",
            $"ZBay_OrderHistory_{DateTime.Now:yyyy-MM-dd}.pdf");
    }

    public IActionResult DownloadExcel()
    {
        int customerId = GetCustomerId();

        var excel = _reportService.GenerateOrdersExcel(customerId);

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"ZBay_OrderHistory_{DateTime.Now:yyyy-MM-dd}.xlsx");
    }
}