using DAL.Services.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Reflection.Metadata;
using ClosedXML.Excel;
using System.IO;

public class ReportService : IReportService
{
    private readonly IOrderService _orderService;

    public ReportService(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public byte[] GenerateOrdersPdf(int customerId)
    {
        var orders = _orderService.GetOrders(customerId);

        var document = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text("ZBay - Order History")
                    .FontSize(20)
                    .Bold();

                page.Content()
                    .Column(column =>
                    {
                        foreach (var order in orders)
                        {
                            column.Item().PaddingTop(20);

                            column.Item().Text($"Order #{order.ID}")
                                .Bold()
                                .FontSize(16);

                            column.Item().Text($"Date: {order.OrderDate:dd MMM yyyy}");

                            column.Item().PaddingBottom(10);

                            foreach (var item in order.OrderItems)
                            {
                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(item.Product.ProductName);

                                    row.ConstantItem(60)
                                        .AlignCenter()
                                        .Text($"x{item.Quantity}");

                                    row.ConstantItem(100)
                                        .AlignRight()
                                        .Text($"{(item.Quantity * item.UnitPrice):0.00} JOD");
                                });
                            }

                            column.Item().PaddingTop(10);

                            column.Item().AlignRight().Text($"Total: {order.TotalAmount:0.00} JOD")
                                .Bold();

                            column.Item().LineHorizontal(1);
                        }
                    });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateOrdersExcel(int customerId)
    {
        var orders = _orderService.GetOrders(customerId);

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Order History");

        worksheet.Cell(1, 1).Value = "Order #";
        worksheet.Cell(1, 2).Value = "Date";
        worksheet.Cell(1, 3).Value = "Product";
        worksheet.Cell(1, 4).Value = "Quantity";
        worksheet.Cell(1, 5).Value = "Unit Price";
        worksheet.Cell(1, 6).Value = "Line Total";

        int row = 2;

        foreach (var order in orders)
        {
            foreach (var item in order.OrderItems)
            {
                worksheet.Cell(row, 1).Value = order.ID;
                worksheet.Cell(row, 2).Value = order.OrderDate;
                worksheet.Cell(row, 3).Value = item.Product.ProductName;
                worksheet.Cell(row, 4).Value = item.Quantity;
                worksheet.Cell(row, 5).Value = item.UnitPrice;
                worksheet.Cell(row, 6).Value = item.Quantity * item.UnitPrice;

                row++;
            }

            row++;
        }

        worksheet.Columns().AdjustToContents();

        worksheet.Range("A1:F1")
            .Style.Font.Bold = true;

        worksheet.Range("A1:F1")
            .Style.Fill.BackgroundColor = XLColor.LightGray;

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}