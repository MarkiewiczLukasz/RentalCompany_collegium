using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Reports;

internal sealed class ReportRepository(IServiceScopeFactory scopeFactory) : Repository(scopeFactory), IReportRepository
{
    public Task<IReadOnlyList<ModelRentalCount>> GetRentalsByModelAsync(DateOnly from, DateOnly to,
        CancellationToken cancellationToken = default)
        => UseDbAsync<IReadOnlyList<ModelRentalCount>>(async db =>
        {
            return await Rentals(db, from, to).ToListAsync(cancellationToken);
        });

    internal static IQueryable<ModelRentalCount> Rentals(RentalDbContext db, DateOnly from, DateOnly to) =>
        db.RentalOrderItems
            .Where(item => (item.Order.Status == RentalOrderStatus.Active || item.Order.Status == RentalOrderStatus.Returned)
                && item.Order.StartDate >= from && item.Order.StartDate <= to)
            .GroupBy(item => new { ModelName = item.Unit.Model.Name, CategoryName = item.Unit.Model.Category.Name })
            .Select(group => new { group.Key.ModelName, group.Key.CategoryName, RentalCount = group.Count() })
            .OrderByDescending(row => row.RentalCount).ThenBy(row => row.ModelName).ThenBy(row => row.CategoryName)
            .Select(row => new ModelRentalCount(row.ModelName, row.CategoryName, row.RentalCount));

    public Task<IReadOnlyList<MonthlyRevenue>> GetMonthlyRevenueAsync(int year, CancellationToken cancellationToken = default)
        => UseDbAsync<IReadOnlyList<MonthlyRevenue>>(async db =>
        {
            var from = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var to = from.AddYears(1);
            var payments = await db.Payments
                .Where(payment => payment.Status == PaymentStatus.Succeeded && payment.CreatedAt >= from && payment.CreatedAt < to)
                .GroupBy(payment => payment.CreatedAt.Month)
                .Select(group => new { Month = group.Key, Count = group.Count(), Total = group.Sum(payment => payment.Amount) })
                .ToListAsync(cancellationToken);
            var damages = await db.ReturnInspections
                .Where(inspection => inspection.InspectedAt >= from && inspection.InspectedAt < to)
                .GroupBy(inspection => inspection.InspectedAt.Month)
                .Select(group => new { Month = group.Key, Total = group.Sum(inspection => inspection.DamageCharge) })
                .ToListAsync(cancellationToken);

            var result = new List<MonthlyRevenue>();
            for (var month = 1; month <= 12; month++)
            {
                var payment = payments.FirstOrDefault(row => row.Month == month);
                var damage = damages.FirstOrDefault(row => row.Month == month);
                if (payment is null && damage is null)
                {
                    continue;
                }

                result.Add(new MonthlyRevenue(month, payment?.Count ?? 0, payment?.Total ?? 0m, damage?.Total ?? 0m));
            }

            return result;
        });
}
