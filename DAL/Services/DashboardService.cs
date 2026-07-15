using DAL;
using DAL.Models;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public List<DashboardMeterModel> GetDashboardMeters()
    {
        return _context.Database
            .SqlQuery<DashboardMeterModel>($"EXEC dbo.GetDashboardMeters")
            .ToList();
    }

    public List<OrdersPerDayModel> GetOrdersPerDay()
    {
        return _context.Database
            .SqlQuery<OrdersPerDayModel>($"EXEC dbo.GetOrdersPerDay")
            .ToList();
    }

    public List<RevenuePerMonthModel> GetRevenuePerMonth()
    {
        return _context.Database
            .SqlQuery<RevenuePerMonthModel>($"EXEC dbo.GetRevenuePerMonth")
            .ToList();
    }
}