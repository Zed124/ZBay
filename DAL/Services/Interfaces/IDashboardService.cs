using DAL.Models;
public interface IDashboardService
{
    List<DashboardMeterModel> GetDashboardMeters();
    List<OrdersPerDayModel> GetOrdersPerDay();
    List<RevenuePerMonthModel> GetRevenuePerMonth();
}