using DAL.Entities;

namespace DAL.Services.Interfaces;

public interface IReportService
{
    byte[] GenerateOrdersPdf(int customerId);
    byte[] GenerateOrdersExcel(int customerId);
}